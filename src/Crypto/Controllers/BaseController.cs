using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace CryptoExchange.Controllers;
[ApiController]
[Route("[controller]")]
public abstract class BaseController : ControllerBase
{
    protected string? GetUserID() => User?.FindFirst(с => с.Type == ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException("User isn't unauthorized");
}