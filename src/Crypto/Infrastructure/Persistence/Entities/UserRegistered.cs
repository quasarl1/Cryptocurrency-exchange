using CryptoExchange.Models;
using CryptoExchange.EventService;
using Microsoft.Net.Http.Headers;
using System.ComponentModel;
namespace CryptoExchange.Events;
public record UserRegisteredEvent : DataPublish, IAuditableInterface
{
    public string UserId { get; init; }
    /*public string? IpAddress { get; init; }
    public string? Email { get; init; }
    public string? PublicName { get; init; }
    public string? UserTag { get; init; }
    */
    public DateTimeOffset RegistrationTime { get; init; }
    public string Action {get; init;} = "UserRegistered";

    public DateTimeOffset? Registered => throw new NotImplementedException();

    public UserRegisteredEvent(string userId, DateTimeOffset registrationTime) 
    {
        UserId = userId;
        RegistrationTime = registrationTime;
    }
}

public interface IAuditService
    {
         Task LogAsync<T>(T audit, CancellationToken token = default) where T : class;
    }
