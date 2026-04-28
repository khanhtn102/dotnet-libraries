namespace Cqrs.Abstractions;

/// <summary>
/// Base marker interface for all requests (commands and queries).
/// </summary>
public interface IRequest<out TResponse>;
