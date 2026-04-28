using Cqrs.Abstractions;

namespace Cqrs.Tests.Fakes;

public sealed record FakeCommand(string Value) : ICommand;

public sealed class FakeCommandHandler : ICommandHandler<FakeCommand>
{
    public bool WasHandled { get; private set; }
    public string? ReceivedValue { get; private set; }

    public Task HandleAsync(FakeCommand command, CancellationToken cancellationToken)
    {
        WasHandled = true;
        ReceivedValue = command.Value;
        return Task.CompletedTask;
    }
}

public sealed record FakeCommandWithResult(int Left, int Right) : ICommand<int>;

public sealed class FakeCommandWithResultHandler : ICommandHandler<FakeCommandWithResult, int>
{
    public Task<int> HandleAsync(FakeCommandWithResult request, CancellationToken cancellationToken)
    {
        return Task.FromResult(request.Left + request.Right);
    }
}
