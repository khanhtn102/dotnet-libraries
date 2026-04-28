namespace Cqrs;

/// <summary>
/// Represents the outcome of an operation that can succeed or fail with an error.
/// </summary>
public class Result
{
    protected Result(bool isSuccess, CqrsError error)
    {
        if (isSuccess && error != CqrsError.None)
        {
            throw new ArgumentException("A successful result cannot have an error.", nameof(error));
        }

        if (!isSuccess && error == CqrsError.None)
        {
            throw new ArgumentException("A failed result must have an error.", nameof(error));
        }

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public CqrsError Error { get; }

    public static Result Success() => new(true, CqrsError.None);

    public static Result Failure(CqrsError error) => new(false, error);

    public static Result<TValue> Success<TValue>(TValue value) => new(value, true, CqrsError.None);

    public static Result<TValue> Failure<TValue>(CqrsError error) => new(default, false, error);
}

/// <summary>
/// Represents the outcome of an operation that returns <typeparamref name="TValue"/> on success.
/// </summary>
public sealed class Result<TValue> : Result
{
    private readonly TValue? _value;

    internal Result(TValue? value, bool isSuccess, CqrsError error)
        : base(isSuccess, error)
    {
        _value = value;
    }

    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Cannot access the value of a failed result.");
}
