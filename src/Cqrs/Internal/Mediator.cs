using Cqrs.Abstractions;

namespace Cqrs.Internal;

internal sealed class Mediator(IServiceProvider serviceProvider) : IMediator
{
    public Task<TResponse> SendAsync<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var requestType = request.GetType();
        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(requestType, typeof(TResponse));

        var handler = serviceProvider.GetService(handlerType)
            ?? throw new InvalidOperationException(
                $"No handler registered for {requestType.Name}. Register an IRequestHandler<{requestType.Name}, {typeof(TResponse).Name}>.");

        var behaviorType = typeof(IPipelineBehavior<,>).MakeGenericType(requestType, typeof(TResponse));
        var behaviors = (IEnumerable<object>?)serviceProvider.GetService(
            typeof(IEnumerable<>).MakeGenericType(behaviorType)) ?? [];

        PipelineStep<TResponse> pipeline = () =>
            InvokeHandlerAsync<TResponse>(handler, request, cancellationToken);

        foreach (var behavior in behaviors.Reverse())
        {
            var current = pipeline;
            pipeline = () => InvokeBehaviorAsync(behavior, request, current, cancellationToken);
        }

        return pipeline();
    }

    public async Task PublishAsync<TNotification>(
        TNotification notification,
        CancellationToken cancellationToken = default)
        where TNotification : INotification
    {
        ArgumentNullException.ThrowIfNull(notification);

        var handlers = serviceProvider
            .GetService(typeof(IEnumerable<INotificationHandler<TNotification>>))
            as IEnumerable<INotificationHandler<TNotification>> ?? [];

        foreach (var handler in handlers)
        {
            await handler.HandleAsync(notification, cancellationToken).ConfigureAwait(false);
        }
    }

    private static Task<TResponse> InvokeHandlerAsync<TResponse>(
        object handler,
        object request,
        CancellationToken cancellationToken)
    {
        var requestType = request.GetType();
        var interfaceType = typeof(IRequestHandler<,>).MakeGenericType(requestType, typeof(TResponse));
        var method = interfaceType.GetMethod(nameof(IRequestHandler<IRequest<TResponse>, TResponse>.HandleAsync))
            ?? throw new InvalidOperationException(
                $"Handler {handler.GetType().Name} does not implement HandleAsync.");

        return (Task<TResponse>)method.Invoke(handler, [request, cancellationToken])!;
    }

    private static Task<TResponse> InvokeBehaviorAsync<TResponse>(
        object behavior,
        object request,
        PipelineStep<TResponse> continuation,
        CancellationToken cancellationToken)
    {
        var method = behavior.GetType().GetMethod(nameof(IPipelineBehavior<IRequest<TResponse>, TResponse>.HandleAsync))
            ?? throw new InvalidOperationException(
                $"Behavior {behavior.GetType().Name} does not implement HandleAsync.");

        return (Task<TResponse>)method.Invoke(behavior, [request, continuation, cancellationToken])!;
    }
}
