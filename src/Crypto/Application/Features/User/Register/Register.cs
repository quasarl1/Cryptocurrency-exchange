
using System.ComponentModel.DataAnnotations;
using CryptoExchange.Common.Response;
using CryptoExchange.Models;
using MediatR;
using CryptoExchange.Data;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;
using UserDomain = CryptoExchange.Models.User;
using CryptoExchange.Events;
using StackExchange.Redis;
using BCrypt.Net;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Text.Json;
namespace CryptoExchange.Features;
public class RegisterHandler : IRequestHandler<RecordRegister,BaseResponse<UserDto>>
{
    private readonly IEventPublisher publisher;
    private readonly DataBase db;
    private readonly ILogger ilogger;
    private const int PasswordWorkFactor = 11;
    private readonly StackExchange.Redis.IDatabase redis;
    public RegisterHandler(ILogger<RegisterHandler> _logger, IEventPublisher _publisher, DataBase _db, IConnectionMultiplexer _multiplexer)
    {
        ilogger = _logger;
        publisher = _publisher ?? throw new ArgumentNullException(nameof(_publisher));
        db = _db;
        redis = _multiplexer.GetDatabase();
    }
    public async Task<BaseResponse< UserDto>> Handle(RecordRegister record, CancellationToken cancellationToken)
    {
        var user = await db.authUsers.AsNoTracking().AnyAsync(u => u.Login.Value == record.Login.Value,cancellationToken);
        if(user) throw new InvalidOperationException("Login is already used");
        var password = BCrypt.Net.BCrypt.HashPassword(record.Password.Value, workFactor : PasswordWorkFactor);
        var userModel = new UserDomain
        (
            // ip adress - register
            record.Name,
            record.UserTag,
            false,
            DateTime.UtcNow
        );
        var authModel = new AuthUser
        (
            userModel.Id,
            record.Login,
            password,
            userModel
        );
        using var IDbContextTransaction = await db.Database.BeginTransactionAsync(cancellationToken);
        try 
        {
        await db.users.AddAsync(userModel,cancellationToken);
        await db.authUsers.AddAsync(authModel,cancellationToken);
        await db.SaveChangesAsync();

        await IDbContextTransaction.CommitAsync(cancellationToken);
        }

        catch(Exception ex)
        {
            await IDbContextTransaction.RollbackAsync(cancellationToken);
            
            /*var key = $"{ex.GetType().Name}:v1:{ex.TargetSite?.DeclaringType?.Name}:{ex.TargetSite?.Name}";
             var rediscache = await redis.StringSetAsync(key,ex.Message,TimeSpan.FromMinutes(20));
            */

            ilogger.LogError(ex, "Registration Failed.");
            throw;
        }
        var b =new UserRegisteredEvent(userId: userModel.Id,registrationTime: DateTime.UtcNow);
        await publisher.PublishAsync(b, cancellationToken);
        var rediskey = $"user:login:v1:{authModel.Login.Value}";
        var cache = new UserCacheDto(userModel.Id.ToString(), record.Login.Value, authModel.Password);
        await redis.StringSetAsync(rediskey, JsonSerializer.Serialize(cache), TimeSpan.FromMinutes(10));

        var UserDto = new UserDto
        {
        UserTag = userModel.Tag.ToString(),
        Id = userModel.Id,
        IsBlocked = false,
        };
        return BaseResponse<UserDto>.Ok(UserDto);
    }
}