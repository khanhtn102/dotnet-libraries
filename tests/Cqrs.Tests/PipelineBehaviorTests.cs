using Cqrs.Abstractions;
using Cqrs.Tests.Fakes;
using Microsoft.Extensions.DependencyInjection;

namespace Cqrs.Tests;

public sealed class PipelineBehaviorTests
{
    public PipelineBehaviorTests()
    {
        FakeLoggingBehavior<FakeQuery, string>.Log.Clear();
        FakeValidationBehavior<FakeQuery, string>.Log.Clear();
    }

    [Fact]
    public async Task Behaviors_ExecuteInRegistrationOrder()
    {
        var services = new ServiceCollection();
        services.AddCqrs(typeof(PipelineBehaviorTests).Assembly);
        services.AddCqrsBehavior(typeof(FakeLoggingBehavior<,>));
        var provider = services.BuildServiceProvider();
        var sender = provider.GetRequiredService<ISender>();

        var result = await sender.SendAsync(new FakeQuery(1));

        Assert.Equal("Result-1", result);

        var log = FakeLoggingBehavior<FakeQuery, string>.Log;
        Assert.Equal(2, log.Count);
        Assert.Equal("Before:FakeQuery", log[0]);
        Assert.Equal("After:FakeQuery", log[1]);
    }

    [Fact]
    public async Task MultipleBehaviors_ExecuteAsChain()
    {
        var services = new ServiceCollection();
        services.AddCqrs(typeof(PipelineBehaviorTests).Assembly);
        services.AddCqrsBehavior(typeof(FakeValidationBehavior<,>));
        services.AddCqrsBehavior(typeof(FakeLoggingBehavior<,>));
        var provider = services.BuildServiceProvider();
        var sender = provider.GetRequiredService<ISender>();

        await sender.SendAsync(new FakeQuery(1));

        var validationLog = FakeValidationBehavior<FakeQuery, string>.Log;
        var loggingLog = FakeLoggingBehavior<FakeQuery, string>.Log;

        Assert.Single(validationLog);
        Assert.Equal("Validate:FakeQuery", validationLog[0]);
        Assert.Equal(2, loggingLog.Count);
        Assert.Equal("Before:FakeQuery", loggingLog[0]);
        Assert.Equal("After:FakeQuery", loggingLog[1]);
    }
}
