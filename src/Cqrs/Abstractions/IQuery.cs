namespace Cqrs.Abstractions;

/// <summary>
/// Marker interface for a query that returns <typeparamref name="TResponse"/>.
/// </summary>
public interface IQuery<out TResponse> : IRequest<TResponse>;
