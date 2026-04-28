using Cqrs.Abstractions;
using Cqrs.Tests.Fakes;
using Microsoft.Extensions.DependencyInjection;

namespace Cqrs.Tests;

public sealed class PublisherTests
{
    private readonly IPublisher _publisher;

    public PublisherTests()
    {
        var services = new ServiceCollection();
        services.AddCqrs(typeof(PublisherTests).Assembly);
        var provider = services.BuildServiceProvider();
        _publisher = provider.GetRequiredService<IPublisher>();

        FakeNotificationHandlerA.ReceivedMessages.Clear();
        FakeNotificationHandlerB.ReceivedMessages.Clear();
    }

    [Fact]
    public async Task PublishAsync_NotifiesAllHandlers()
    {
        var notification = new FakeNotification("hello");

        await _publisher.PublishAsync(notification);

        Assert.Single(FakeNotificationHandlerA.ReceivedMessages);
        Assert.Equal("A:hello", FakeNotificationHandlerA.ReceivedMessages[0]);
        Assert.Single(FakeNotificationHandlerB.ReceivedMessages);
        Assert.Equal("B:hello", FakeNotificationHandlerB.ReceivedMessages[0]);
    }

    [Fact]
    public async Task PublishAsync_NullNotification_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _publisher.PublishAsync<FakeNotification>(null!));
    }

    [Fact]
    public async Task PublishAsync_NoHandlers_DoesNotThrow()
    {
        var services = new ServiceCollection();
        services.AddCqrs(typeof(PublisherTests).Assembly);
        var provider = services.BuildServiceProvider();
        var publisher = provider.GetRequiredService<IPublisher>();

        await publisher.PublishAsync(new UnhandledNotification());
    }

    private sealed record UnhandledNotification : INotification;
}
