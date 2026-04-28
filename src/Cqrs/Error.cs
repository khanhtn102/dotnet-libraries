namespace Cqrs;

/// <summary>
/// Represents a domain error with a code and description.
/// </summary>
public sealed record CqrsError(string Code, string Description)
{
    public static readonly CqrsError None = new(string.Empty, string.Empty);
    public static readonly CqrsError NullValue = new("Error.NullValue", "The provided value was null.");
}
