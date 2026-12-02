using DevPayloadPlayground.Core.Services;
using Xunit;

namespace DevPayloadPlayground.Core.Tests;

public sealed class JwtDecoderServiceTests
{
    private readonly JwtDecoderService _sut = new();

    // Header: {"alg":"HS256","typ":"JWT"}
    // Payload: {"sub":"123","name":"Ada","iat":1700000000,"exp":1893456000}
    private const string ValidSampleJwt =
        "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9." +
        "eyJzdWIiOiIxMjMiLCJuYW1lIjoiQWRhIiwiaWF0IjoxNzAwMDAwMDAwLCJleHAiOjE4OTM0NTYwMDB9." +
        "signature";

    [Fact]
    public void Decode_ValidJwt_ExtractsHeaderPayloadAndTimestamps()
    {
        var result = _sut.Decode(ValidSampleJwt);

        Assert.True(result.IsSuccess);
        Assert.Null(result.ErrorMessage);
        Assert.NotNull(result.HeaderJson);
        Assert.Contains("\"HS256\"", result.HeaderJson);
        Assert.NotNull(result.PayloadJson);
        Assert.Contains("\"Ada\"", result.PayloadJson);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1700000000), result.IssuedAt);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1893456000), result.ExpiresAt);
        Assert.False(result.IsExpired);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Decode_EmptyOrWhitespace_ReturnsFailure(string? input)
    {
        var result = _sut.Decode(input);

        Assert.False(result.IsSuccess);
        Assert.NotNull(result.ErrorMessage);
    }

    [Fact]
    public void Decode_MalformedSegments_ReturnsFailure()
    {
        var result = _sut.Decode("not-a-jwt");

        Assert.False(result.IsSuccess);
        Assert.NotNull(result.ErrorMessage);
    }

    [Fact]
    public void Decode_InvalidBase64Payload_ReturnsFailure()
    {
        var result = _sut.Decode("eyJhbGciOiJIUzI1NiJ9.###invalid###.sig");

        Assert.False(result.IsSuccess);
        Assert.NotNull(result.ErrorMessage);
    }
}