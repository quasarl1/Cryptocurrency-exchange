using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq.Expressions;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using CryptoExchange.Common.Response;
using CryptoExchange.Data;
using CryptoExchange.Events;
using CryptoExchange.Models;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
namespace CryptoExchange.Features;
public class LoginHandler : IRequestHandler<LoginRecord, BaseResponse<AuthDto>>
{
    private readonly DataBase db;
    private readonly IEventPublisher publisher;
    private readonly ILogger logger;
    private readonly IConfiguration config;
    private readonly IDatabase redis;
    public LoginHandler(IEventPublisher _publisher,DataBase _db, ILogger<LoginHandler> _logger,  IConnectionMultiplexer _multiplexer, IConfiguration _config)
    {
        publisher = _publisher;
        db = _db;
        logger = _logger;
        config = _config;
        redis = _multiplexer.GetDatabase();

    }
    public async Task<BaseResponse<AuthDto>> Handle(LoginRecord record, CancellationToken token)
    {
        var redisKey = $"user:login:v1:{record.Login.Value}";
        RedisValue redisCache = await redis.StringGetAsync(redisKey);
        User? user;
    if(redisCache.HasValue)
        {
            var cached = JsonSerializer.Deserialize<UserCacheDto>(redisCache.ToString());
            user = await db.users.AsNoTracking().Include(u => u.AuthUser).FirstOrDefaultAsync(u => u.Id == cached.Id,token);
        }
    else
        {
            user = await db.users.AsNoTracking().Include(u => u.AuthUser).FirstOrDefaultAsync(u => u.AuthUser.Login.Value == record.Login.Value,token);
            if(user is null) throw new InvalidOperationException("Login isn't found");
            if(user is not null) {
            await redis.StringSetAsync(redisKey, JsonSerializer.Serialize(new UserCacheDto(user.Id, user.AuthUser.Login.Value, user.AuthUser.Password.ToString())), TimeSpan.FromMinutes(10));
            }
        }


        using var ContexTransaction = await db.Database.BeginTransactionAsync(token);
try 
{
if(!BCrypt.Net.BCrypt.Verify(record.Password.Value, user.AuthUser.Password)) throw new Exception("incorrect password");
    var claims = new[]
    {
        new Claim(JwtRegisteredClaimNames.Sub, user.Id),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim("login", user.AuthUser!.Login.ToString()), 
        // if user have a tag {claims.Add(new Claim("tag", user.Tag.ToString()));} in future
    };
    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    var jwt = new JwtSecurityToken(
        issuer: config["Jwt:Issuer"],
        audience: config["Jwt:Audience"],
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(15),
        signingCredentials: creds);
    var access = new JwtSecurityTokenHandler().WriteToken(jwt);
    var expiresAt = DateTimeOffset.UtcNow.AddMinutes(15);
    await publisher.PublishAsync(new UserLoginEvent(userid: user.Id, logined: DateTimeOffset.UtcNow), token);
    return BaseResponse<AuthDto>.Ok(new AuthDto
    {
        AccessToken = access,
        ExpiresAt = expiresAt,
        User = new UserDto
        {
            PublicName = user.PublicName?.Value,
            UserTag = user.Tag?.Value,
            Id = user.Id,
            IsBlocked = user.IsBlocked
        }
    });
}
catch(Exception ex)
{
            // place for futher event loging
            await ContexTransaction.RollbackAsync(CancellationToken.None);
            logger.LogError(ex, "Logging's canceled");
            throw;
}
}
}