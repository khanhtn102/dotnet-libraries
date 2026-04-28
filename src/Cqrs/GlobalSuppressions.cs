using System.Diagnostics.CodeAnalysis;

// Marker interfaces are intentional in the CQRS pattern — they enable
// type-safe dispatch and handler resolution via the DI container.
[assembly: SuppressMessage("Design", "CA1040:Avoid empty interfaces", Justification = "Marker interfaces are fundamental to the CQRS pattern for type-safe dispatch.")]

// Mediator is instantiated via DI container, not directly.
[assembly: SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Instantiated via dependency injection.", Scope = "type", Target = "~T:Cqrs.Internal.Mediator")]
