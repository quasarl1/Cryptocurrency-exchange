using System;
namespace CryptoExchange.Events;
public interface IAuditableInterface
{
    string UserId { get; }
    string Action { get; }
    DateTimeOffset? Registered {get;}
} 