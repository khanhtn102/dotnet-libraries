# Cqrs

A lightweight CQRS (Command Query Responsibility Segregation) library for .NET 10. Provides a mediator-based dispatch pipeline with support for commands, queries, notifications, and pipeline behaviors.

## Installation

Add a project reference to `Cqrs`:

```bash
dotnet add reference path/to/src/Cqrs
```

## Setup

Register the CQRS services in your DI container by calling `AddCqrs` with the assemblies that contain your handlers:

```csharp
using Cqrs;

builder.Services.AddCqrs(typeof(Program).Assembly);
```

This will:
- Register `IMediator`, `ISender`, and `IPublisher` as scoped services
- Auto-discover and register all `ICommandHandler`, `IQueryHandler`, and `INotificationHandler` implementations from the specified assemblies

## Commands

Commands represent actions that change state.

### Command with no return value

```csharp
public sealed record DeleteOrderCommand(Guid OrderId) : ICommand;

public sealed class DeleteOrderHandler : ICommandHandler<DeleteOrderCommand>
{
    public async Task HandleAsync(DeleteOrderCommand command, CancellationToken cancellationToken)
    {
        // delete the order
    }
}
```

### Command with a return value

```csharp
public sealed record CreateOrderCommand(string Item, int Quantity) : ICommand<Guid>;

public sealed class CreateOrderHandler : ICommandHandler<CreateOrderCommand, Guid>
{
    public async Task<Guid> HandleAsync(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        var id = Guid.NewGuid();
        // persist the order
        return id;
    }
}
```

## Queries

Queries represent read operations that return data without side effects.

```csharp
public sealed record GetOrderQuery(Guid OrderId) : IQuery<OrderDto>;

public sealed class GetOrderHandler : IQueryHandler<GetOrderQuery, OrderDto>
{
    public async Task<OrderDto> HandleAsync(GetOrderQuery query, CancellationToken cancellationToken)
    {
        // fetch and return the order
    }
}
```

## Dispatching

Inject `ISender` to send commands and queries. Inject `IPublisher` to publish notifications. Use `IMediator` when you need both.

```csharp
public sealed class OrdersController(ISender sender)
{
    public async Task<Guid> Create(string item, int quantity)
    {
        return await sender.SendAsync(new CreateOrderCommand(item, quantity));
    }

    public async Task<OrderDto> Get(Guid id)
    {
        return await sender.SendAsync(new GetOrderQuery(id));
    }
}
```

Prefer `ISender` over `IMediator` when you only need to send requests. This makes dependencies explicit and keeps the API surface minimal.

## Notifications

Notifications (domain events) can be handled by multiple handlers. All registered handlers execute sequentially.

```csharp
public sealed record OrderCreatedNotification(Guid OrderId) : INotification;

public sealed class SendConfirmationEmail : INotificationHandler<OrderCreatedNotification>
{
    public async Task HandleAsync(OrderCreatedNotification notification, CancellationToken cancellationToken)
    {
        // send email
    }
}

public sealed class UpdateInventory : INotificationHandler<OrderCreatedNotification>
{
    public async Task HandleAsync(OrderCreatedNotification notification, CancellationToken cancellationToken)
    {
        // update stock
    }
}
```

Publish from anywhere using `IPublisher`:

```csharp
await publisher.PublishAsync(new OrderCreatedNotification(orderId));
```

## Pipeline Behaviors

Pipeline behaviors wrap the request handling pipeline, enabling cross-cutting concerns like logging, validation, and caching. They execute in registration order, forming a chain around the handler.

```csharp
public sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> HandleAsync(
        TRequest request,
        PipelineStep<TResponse> continuation,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Handling {RequestName}", typeof(TRequest).Name);

        var result = await continuation();

        logger.LogInformation("Handled {RequestName}", typeof(TRequest).Name);

        return result;
    }
}
```

Register behaviors as open generics. Order of registration determines execution order:

```csharp
builder.Services.AddCqrsBehavior(typeof(LoggingBehavior<,>));
builder.Services.AddCqrsBehavior(typeof(ValidationBehavior<,>));
```

With this registration, every request flows through: **Logging -> Validation -> Handler -> Validation -> Logging**.

## Result Type

The library includes a `Result` / `Result<T>` type for explicit error handling without exceptions:

```csharp
public sealed class CreateOrderHandler : ICommandHandler<CreateOrderCommand, Result<Guid>>
{
    public Task<Result<Guid>> HandleAsync(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        if (command.Quantity <= 0)
        {
            return Task.FromResult(Result.Failure<Guid>(
                new CqrsError("Order.InvalidQuantity", "Quantity must be greater than zero.")));
        }

        var id = Guid.NewGuid();
        return Task.FromResult(Result.Success(id));
    }
}
```

Check the result at the call site:

```csharp
var result = await sender.SendAsync(new CreateOrderCommand("Widget", 0));

if (result.IsFailure)
{
    Console.WriteLine($"{result.Error.Code}: {result.Error.Description}");
    return;
}

var orderId = result.Value;
```

## API Reference

| Interface | Purpose |
| --- | --- |
| `ICommand` | Marker for commands with no return value |
| `ICommand<TResponse>` | Marker for commands that return a value |
| `IQuery<TResponse>` | Marker for queries |
| `INotification` | Marker for domain events / notifications |
| `ICommandHandler<TCommand>` | Handles a void command |
| `ICommandHandler<TCommand, TResponse>` | Handles a command returning `TResponse` |
| `IQueryHandler<TQuery, TResponse>` | Handles a query returning `TResponse` |
| `INotificationHandler<TNotification>` | Handles a notification |
| `IPipelineBehavior<TRequest, TResponse>` | Middleware wrapping the request pipeline |
| `ISender` | Dispatches commands and queries |
| `IPublisher` | Publishes notifications to all handlers |
| `IMediator` | Combines `ISender` + `IPublisher` |

| Extension Method | Purpose |
| --- | --- |
| `AddCqrs(assemblies)` | Registers mediator and auto-discovers handlers |
| `AddCqrsBehavior(type)` | Registers an open-generic pipeline behavior |
