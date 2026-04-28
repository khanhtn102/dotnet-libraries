using Cqrs.Abstractions;

namespace Cqrs.Tests.Fakes;

public sealed class FakeLoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public static readonly List<string> Log = [];

    public async Task<TResponse> HandleAsync(
        TRequest request,
        PipelineStep<TResponse> continuation,
        CancellationToken cancellationToken)
    {
        Log.Add($"Before:{typeof(TRequest).Name}");
        var result = await continuation();
        Log.Add($"After:{typeof(TRequest).Name}");
        return result;
    }
}

public sealed class FakeValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public static readonly List<string> Log = [];

    public async Task<TResponse> HandleAsync(
        TRequest request,
        PipelineStep<TResponse> continuation,
        CancellationToken cancellationToken)
    {
        Log.Add($"Validate:{typeof(TRequest).Name}");
        return await continuation();
    }
}
