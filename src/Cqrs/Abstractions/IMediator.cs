namespace Cqrs.Abstractions;

/// <summary>
/// Combines <see cref="ISender"/> and <see cref="IPublisher"/> into a single dispatch interface.
/// </summary>
/// <remarks>
/// Prefer <see cref="ISender"/> when you only need to send commands/queries.
/// Use <see cref="IMediator"/> when you also need to publish notifications.
/// </remarks>
public interface IMediator : ISender, IPublisher;
