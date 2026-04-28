using Cqrs.Abstractions;

namespace Cqrs.Tests.Fakes;

public sealed record FakeQuery(int Id) : IQuery<string>;

public sealed class FakeQueryHandler : IQueryHandler<FakeQuery, string>
{
    public Task<string> HandleAsync(FakeQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult($"Result-{request.Id}");
    }
}
