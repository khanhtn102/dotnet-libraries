namespace Cqrs.Abstractions;

/// <summary>
/// Sends a request (command or query) through the pipeline to its handler.
/// </summary>
public interface ISender
{
    Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
}
