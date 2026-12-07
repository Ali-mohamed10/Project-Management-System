using TaskFlow.Application.Common;
using Xunit;

namespace TaskFlow.UnitTests;

public class ServiceResultTests
{
    [Fact]
    public void Success_HasNoErrors()
    {
        var result = ServiceResult.Success();
        Assert.True(result.Succeeded);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Failure_PreservesErrors()
    {
        var result = ServiceResult.Failure("First error", "Second error");
        Assert.False(result.Succeeded);
        Assert.Equal(new[] { "First error", "Second error" }, result.Errors);
    }

    [Fact]
    public void GenericSuccess_PreservesPayload()
    {
        var result = ServiceResult<int>.Success(42);
        Assert.True(result.Succeeded);
        Assert.Equal(42, result.Data);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void GenericFailure_HasNoPayload()
    {
        var result = ServiceResult<string>.Failure("Not found");
        Assert.False(result.Succeeded);
        Assert.Null(result.Data);
        Assert.Equal("Not found", Assert.Single(result.Errors));
    }
}
