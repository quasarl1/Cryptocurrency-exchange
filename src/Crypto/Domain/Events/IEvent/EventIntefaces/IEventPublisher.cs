using System.Threading;
using Hangfire.Storage.Monitoring;

namespace CryptoExchange.Events;
public interface IEventPublisher
{
    Task<T> PublishAsync<T>(T data, CancellationToken ct = default ) where T : DataPublish;
}