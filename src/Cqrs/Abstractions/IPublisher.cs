namespace Cqrs.Abstractions;

/// <summary>
/// Publishes a notification to all registered handlers.
/// </summary>
public interface IPublisher
{
    Task PublishAsync<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
        where TNotification : INotification;
}
