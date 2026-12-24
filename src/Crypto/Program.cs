using System.Reflection.Metadata;
using CryptoExchange.Data;

// ==>read ENV<== 
using DotNetEnv;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using CryptoExchange;
using Serilog;
using MediatR;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Hangfire;
using Hangfire.SqlServer;
using Hangfire.PostgreSql;
using CryptoExchange.Jobs;
using CryptoExchange.EventService;
using CryptoExchange.Events;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Metrics;
using FluentAssertions;
using OpenTelemetry.Exporter;
using Scalar.AspNetCore;
using StackExchange.Redis;
using Hangfire.Dashboard;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables();
builder.Services.AddOpenApi();
var names = builder.Configuration.GetSection("Forbidden_names:Names").Get<string[]>() ?? [];

var serviceName = "CryptoExchange.Api";
var serviceVersion = "1.0.0";
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource
        .AddService(serviceName: serviceName, serviceVersion: serviceVersion))
    
    //   Tracing
    .WithTracing(tracing =>
    {
        tracing

            .AddAspNetCoreInstrumentation() 

            .AddEntityFrameworkCoreInstrumentation(options =>
            {
                options.SetDbStatementForText = true; 
            })
            .AddOtlpExporter(options =>
            {
                options.Endpoint = new Uri("http://jaeger:4317");
            })
            .AddConsoleExporter(); 
            
    })

    // Metrics
    .WithMetrics(metrics =>
    {
        metrics
            // take asp.net
            .AddAspNetCoreInstrumentation()
            // take
            .AddRuntimeInstrumentation()
            // per 5 sec runtime
            .AddConsoleExporter();
        metrics.AddReader(new PeriodicExportingMetricReader(
            new ConsoleMetricExporter(new ConsoleExporterOptions()),
            5000
        ));
    });


PublicName.LoadReserved(names);

builder.Host.UseSerilog((context, services, config) => config
    .ReadFrom.Configuration(context.Configuration)   //different levels
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .WriteTo.Console() 
    .WriteTo.File(
        path: "logs/log-.txt",
        rollingInterval: RollingInterval.Day,        // create new files every day
        retainedFileCountLimit: 14));   //how much files




static string RequireEnv(string name) =>
    Environment.GetEnvironmentVariable(name)
    ?? throw new InvalidOperationException($"Environment variable '{name}' is not set");

Env.Load("Docker.env");

// TAKING FROM ===>DOCKER.ENV<===
var host = RequireEnv("DB_HOST");
var port = RequireEnv("DB_PORT");
var db_ = RequireEnv("DB_NAME");
var user = RequireEnv("DB_USER");
var pass = RequireEnv("DB_PASSWORD");

var connectionString = $"Host={host};Port={port};Database={db_};Username={user};Password={pass}";

// REDIS connection
var redisHost = Environment.GetEnvironmentVariable("REDIS_HOST") ?? "localhost";
var redisPort = Environment.GetEnvironmentVariable("REDIS_PORT") ?? "6379";
var redisConnectionString = $"{redisHost}:{redisPort}";

builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
    ConnectionMultiplexer.Connect(redisConnectionString));
    
builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UsePostgreSqlStorage(c => c.UseNpgsqlConnection(connectionString))); 
builder.Services.AddScoped<IEventPublisher, OutboxEventPublisher>();
builder.Services.AddScoped<AuditService>(); 
builder.Services.AddTransient<ProccessOutBoxJob>();

builder.Services.AddHangfireServer();

builder.Services.AddControllers();


builder.Services.AddDbContext<DataBase>(options => 
    options.UseNpgsql(connectionString));


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.SelectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
//validation + creating a service

var secretKey = builder.Configuration["Jwt:Key"];

builder.Services.AddAuthorization();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.TokenValidationParameters = new TokenValidationParameters {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
        }; 
    });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    try {
    var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
    RecurringJob.AddOrUpdate<ProccessOutBoxJob>(
        "process-outbox",
        job => job.ExecuteAsync(CancellationToken.None),
        Cron.Minutely);
    }
    catch(PostgreSqlDistributedLockException ex)
    {
        app.Logger.LogWarning(ex, "Could not acquire recurring job lock, will retry later");
    }
}

app.UseSerilogRequestLogging();
// app.UseMiddleware<Checker>(); //add #1
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.UseHangfireDashboard("/hangfire", new DashboardOptions
    {
        Authorization = new IDashboardAuthorizationFilter[] {}
    }); 
}
app.UseAuthentication();
app.UseAuthorization(); 
app.MapControllers();
app.Run();