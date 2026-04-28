using System.Reflection;
using Cqrs.Abstractions;
using Cqrs.Internal;
using Microsoft.Extensions.DependencyInjection;

namespace Cqrs;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the CQRS mediator and discovers all handlers from the specified assemblies.
    /// </summary>
    public static IServiceCollection AddCqrs(
        this IServiceCollection services,
        params Assembly[] assemblies)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(assemblies);

        if (assemblies.Length == 0)
        {
            throw new ArgumentException("At least one assembly must be provided for handler discovery.", nameof(assemblies));
        }

        services.AddScoped<IMediator, Mediator>();
        services.AddScoped<ISender>(sp => sp.GetRequiredService<IMediator>());
        services.AddScoped<IPublisher>(sp => sp.GetRequiredService<IMediator>());

        RegisterHandlers(services, assemblies, typeof(IRequestHandler<,>));
        RegisterHandlers(services, assemblies, typeof(INotificationHandler<>));

        return services;
    }

    /// <summary>
    /// Registers an open-generic pipeline behavior. Behaviors execute in registration order.
    /// </summary>
    public static IServiceCollection AddCqrsBehavior(
        this IServiceCollection services,
        Type behaviorType)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(behaviorType);

        if (!behaviorType.IsGenericTypeDefinition)
        {
            throw new ArgumentException(
                $"Behavior type must be an open generic type definition (e.g., typeof(LoggingBehavior<,>)). Got: {behaviorType.Name}",
                nameof(behaviorType));
        }

        services.AddTransient(typeof(IPipelineBehavior<,>), behaviorType);

        return services;
    }

    private static void RegisterHandlers(
        IServiceCollection services,
        Assembly[] assemblies,
        Type openGenericInterface)
    {
        var handlerTypes = assemblies
            .SelectMany(a => a.GetTypes())
            .Where(t => t is { IsAbstract: false, IsInterface: false, IsGenericTypeDefinition: false })
            .SelectMany(t => t.GetInterfaces()
                .Where(i => i.IsGenericType && IsAssignableToGenericType(i, openGenericInterface))
                .Select(i => new { ServiceType = i, ImplementationType = t }));

        foreach (var handler in handlerTypes)
        {
            services.AddScoped(handler.ServiceType, handler.ImplementationType);
        }
    }

    private static bool IsAssignableToGenericType(Type givenType, Type openGenericType)
    {
        if (givenType.IsGenericType && givenType.GetGenericTypeDefinition() == openGenericType)
        {
            return true;
        }

        return givenType.GetInterfaces()
            .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == openGenericType);
    }
}
