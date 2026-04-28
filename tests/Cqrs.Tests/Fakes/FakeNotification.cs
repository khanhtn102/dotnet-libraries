using Cqrs.Abstractions;

namespace Cqrs.Tests.Fakes;

public sealed record FakeNotification(string Message) : INotification;

public sealed class FakeNotificationHandlerA : INotificationHandler<FakeNotification>
{
    public static readonly List<string> ReceivedMessages = [];

    public Task HandleAsync(FakeNotification notification, CancellationToken cancellationToken)
    {
        ReceivedMessages.Add($"A:{notification.Message}");
        return Task.CompletedTask;
    }
}

public sealed class FakeNotificationHandlerB : INotificationHandler<FakeNotification>
{
    public static readonly List<string> ReceivedMessages = [];

    public Task HandleAsync(FakeNotification notification, CancellationToken cancellationToken)
    {
        ReceivedMessages.Add($"B:{notification.Message}");
        return Task.CompletedTask;
    }
}
