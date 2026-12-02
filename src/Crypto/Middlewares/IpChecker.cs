using System.Net;
namespace CryptoExchange;
public class Ipchecker(RequestDelegate _next)
{
    public async Task InvokeAsync(HttpContext http)
    {
        var ip = http.Connection.RemoteIpAddress?.ToString();
        http.Items["ClientIpAdress"] = ip;
        await _next(http);
    }
}