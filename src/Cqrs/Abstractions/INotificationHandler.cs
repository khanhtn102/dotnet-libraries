namespace Cqrs.Abstractions;

/// <summary>
/// Handles a notification (domain event). Multiple handlers can subscribe to the same notification.
/// </summary>
public interface INotificationHandler<in TNotification>
    where TNotification : INotification
{
    Task HandleAsync(TNotification notification, CancellationToken cancellationToken);
}
