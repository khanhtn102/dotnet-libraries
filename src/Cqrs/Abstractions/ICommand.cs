namespace Cqrs.Abstractions;

/// <summary>
/// Marker interface for a command that returns no result.
/// </summary>
public interface ICommand : IRequest<Unit>;

/// <summary>
/// Marker interface for a command that returns <typeparamref name="TResponse"/>.
/// </summary>
public interface ICommand<out TResponse> : IRequest<TResponse>;
