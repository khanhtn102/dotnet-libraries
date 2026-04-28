using Cqrs.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Cqrs.Tests;

public sealed class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddCqrs_RegistersMediator()
    {
        var services = new ServiceCollection();
        services.AddCqrs(typeof(ServiceCollectionExtensionsTests).Assembly);
        var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetService<IMediator>());
        Assert.NotNull(provider.GetService<ISender>());
        Assert.NotNull(provider.GetService<IPublisher>());
    }

    [Fact]
    public void AddCqrs_SenderAndPublisherResolveSameMediator()
    {
        var services = new ServiceCollection();
        services.AddCqrs(typeof(ServiceCollectionExtensionsTests).Assembly);
        var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        var publisher = scope.ServiceProvider.GetRequiredService<IPublisher>();

        Assert.Same(mediator, sender);
        Assert.Same(mediator, publisher);
    }

    [Fact]
    public void AddCqrs_NoAssemblies_ThrowsArgumentException()
    {
        var services = new ServiceCollection();
        Assert.Throws<ArgumentException>(() => services.AddCqrs());
    }

    [Fact]
    public void AddCqrsBehavior_NonGenericType_ThrowsArgumentException()
    {
        var services = new ServiceCollection();
        Assert.Throws<ArgumentException>(
            () => services.AddCqrsBehavior(typeof(string)));
    }
}
