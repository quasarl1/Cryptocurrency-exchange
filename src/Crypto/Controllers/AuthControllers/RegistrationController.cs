using CryptoExchange.Common.Response;
using CryptoExchange.Features;
using CryptoExchange.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CryptoExchange.Controllers;
[ApiController]
[Route("api/[controller]")]
public class RegistrationController(IMediator mediatr) : BaseController
{

    [HttpPost("crypto/main/registration")]
    public async Task<ActionResult<BaseResponse<UserDto>>> Registration([FromBody] RecordRegister record, CancellationToken token)
    {
        var response = await mediatr.Send(record);
        if (!response.Success)
        {
            return BadRequest(response);
        }
        return Ok(response);
    }
}