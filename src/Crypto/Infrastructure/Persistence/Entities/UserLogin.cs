using CryptoExchange.Events;
using CryptoExchange.Models;
namespace CryptoExchange;
public record UserLoginEvent : DataPublish, IAuditableInterface
{
    public string UserId {get;init;}
    public string Action {get;init;} =  "UserLogined";
    public DateTimeOffset? Registered { get; init; }
    public DateTimeOffset? Logined {get;init;}
    public UserLoginEvent(string userid, DateTimeOffset logined) 
    {
        UserId = userid;
        Logined = logined;
    }

}
