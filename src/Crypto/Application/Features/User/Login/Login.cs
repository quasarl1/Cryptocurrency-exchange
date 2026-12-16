using CryptoExchange.Common.Response;
using CryptoExchange.Data;
using CryptoExchange.Models;
using MediatR;
using StackExchange.Redis;

/* namespace CryptoExchange.Features;
public class LoginHandler : IRequestHandler<LoginRecord, BaseResponse<UserDto>>
{
    private readonly DataBase db;
    private readonly ILogger logger;
    private readonly IConfiguration config;
    private readonly IConnectionMultiplexer redis;
    private readonly IDatabase cache;
    public LoginHandler(DataBase _db, ILogger<LoginHandler> _logger,  IConnectionMultiplexer _redis, IConfiguration _config)
    {
        db = _db;
        logger = _logger;
        config = _config;

    }
    public async Task<BaseResponse<UserDto>> Handle(LoginRecord record, CancellationToken token)
    {
    }
}
*/