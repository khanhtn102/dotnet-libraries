namespace Cqrs.Tests;

public sealed class ResultTests
{
    [Fact]
    public void Success_IsSuccessTrue()
    {
        var result = Result.Success();

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal(CqrsError.None, result.Error);
    }

    [Fact]
    public void Failure_IsFailureTrue()
    {
        var error = new CqrsError("Test.Error", "Something went wrong.");
        var result = Result.Failure(error);

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Equal(error, result.Error);
    }

    [Fact]
    public void SuccessWithValue_ReturnsValue()
    {
        var result = Result.Success(42);

        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void FailureWithValue_ThrowsOnValueAccess()
    {
        var error = new CqrsError("Test.Error", "fail");
        var result = Result.Failure<int>(error);

        Assert.True(result.IsFailure);
        Assert.Throws<InvalidOperationException>(() => result.Value);
    }

    [Fact]
    public void SuccessValue_CanBeNull_WhenTypeIsNullable()
    {
        var result = Result.Success<string?>(null);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Failure_WithNoError_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Result.Failure(CqrsError.None));
    }
}
