using System.Collections.Immutable;
using CryptoExchange.Common.Response;
using CryptoExchange.Features;
using Hangfire.Storage.Monitoring;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CryptoExchange.Controllers;
[ApiController]
[Route("api/[controller]")]
public class LoginController(IMediator mediator) : BaseController
{
    [HttpPost("crypto/login")]
    public async Task<BaseResponse<AuthDto>> Login([FromBody] LoginRecord record)
    {
        return await mediator.Send(record);
    } 
} 