using System;
using System.Linq.Expressions;
using System.Net;
using System.Text.Json;
using CryptoExchange.Common.Response;
using CryptoExchange.Data;
using CryptoExchange.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
namespace CryptoExchange.Features;
public class LoginHandler : IRequestHandler<LoginRecord, BaseResponse<UserDto>>
{
    private readonly DataBase db;
    private readonly ILogger logger;
    private readonly IConfiguration config;
    private readonly IDatabase redis;
    public LoginHandler(DataBase _db, ILogger<LoginHandler> _logger,  IConnectionMultiplexer _multiplexer, IConfiguration _config)
    {
        db = _db;
        logger = _logger;
        config = _config;
        redis = _multiplexer.GetDatabase();

    }
    public async Task<BaseResponse<UserDto>> Handle(LoginRecord record, CancellationToken token)
    {
        var redisKey = $"user:login:v1:{record.Login}";
        RedisValue redisCache = await redis.StringGetAsync(redisKey);
        User? user;

    if(redisCache.HasValue)
        {
            user = JsonSerializer.Deserialize<User>(redisCache.ToString());
        }
    else
        {
            user = await db.users.AsNoTracking().Include(u => u.AuthUser).FirstOrDefaultAsync(u => u.AuthUser.Login == record.Login,token);
            if(user is null) throw new InvalidOperationException("Login isn't found");
        }

        using var ContexTransaction = await db.Database.BeginTransactionAsync(token);
try 
{

    if(!BCrypt.Net.BCrypt.Verify(record.Password.ToString(), user.AuthUser.Password.ToString())) return BaseResponse<UserDto>.Fail("invalid credentials");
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