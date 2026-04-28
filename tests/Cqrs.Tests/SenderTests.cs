using Cqrs.Abstractions;
using Cqrs.Tests.Fakes;
using Microsoft.Extensions.DependencyInjection;

namespace Cqrs.Tests;

public sealed class SenderTests
{
    private readonly ISender _sender;

    public SenderTests()
    {
        var services = new ServiceCollection();
        services.AddCqrs(typeof(SenderTests).Assembly);
        var provider = services.BuildServiceProvider();
        _sender = provider.GetRequiredService<ISender>();
    }

    [Fact]
    public async Task SendAsync_Command_ExecutesHandler()
    {
        var command = new FakeCommand("test");

        var result = await _sender.SendAsync(command);

        Assert.Equal(Unit.Value, result);
    }

    [Fact]
    public async Task SendAsync_CommandWithResult_ReturnsValue()
    {
        var command = new FakeCommandWithResult(3, 5);

        int result = await _sender.SendAsync(command);

        Assert.Equal(8, result);
    }

    [Fact]
    public async Task SendAsync_Query_ReturnsValue()
    {
        var query = new FakeQuery(42);

        string result = await _sender.SendAsync(query);

        Assert.Equal("Result-42", result);
    }

    [Fact]
    public async Task SendAsync_NullRequest_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _sender.SendAsync<string>(null!));
    }

    [Fact]
    public async Task SendAsync_UnregisteredHandler_ThrowsInvalidOperationException()
    {
        var services = new ServiceCollection();
        services.AddCqrs(typeof(SenderTests).Assembly);

        var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<ISender>();

        var unregisteredQuery = new UnregisteredQuery();
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => mediator.SendAsync(unregisteredQuery));
    }

    private sealed record UnregisteredQuery : IQuery<string>;
}
