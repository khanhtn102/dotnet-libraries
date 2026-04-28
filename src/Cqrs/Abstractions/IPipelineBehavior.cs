namespace Cqrs.Abstractions;

/// <summary>
/// Delegate representing the next step in the pipeline.
/// </summary>
public delegate Task<TResponse> PipelineStep<TResponse>();

/// <summary>
/// Pipeline behavior that wraps request handling, enabling cross-cutting concerns
/// such as logging, validation, caching, and transaction management.
/// </summary>
/// <remarks>
/// Behaviors execute in registration order, forming a chain around the handler.
/// Call <paramref name="continuation"/> to continue the pipeline or short-circuit by returning early.
/// </remarks>
public interface IPipelineBehavior<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    Task<TResponse> HandleAsync(
        TRequest request,
        PipelineStep<TResponse> continuation,
        CancellationToken cancellationToken);
}
