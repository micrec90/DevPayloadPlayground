using DevPayloadPlayground.Core.Services;

namespace DevPayloadPlayground.Core.Tests;

public sealed class JsonToolServiceTests
{
    private readonly JsonToolService _sut = new();

    [Fact]
    public void Format_ValidJsonPrettify_ReturnsIndentedJson()
    {
        var result = _sut.Format("""{"b":2,"a":1}""", minify: false);

        Assert.True(result.IsValid);
        Assert.Null(result.ErrorMessage);
        Assert.NotNull(result.OutputJson);
        Assert.Contains(Environment.NewLine, result.OutputJson);
    }

    [Fact]
    public void Format_ValidJsonMinify_ReturnsCompactJson()
    {
        var pretty = "{\n  \"a\": 1,\n  \"b\": 2\n}";

        var result = _sut.Format(pretty, minify: true);

        Assert.True(result.IsValid);
        Assert.Equal("""{"a":1,"b":2}""", result.OutputJson);
    }

    [Fact]
    public void Format_InvalidJson_ReturnsErrorWithLineNumber()
    {
        var invalid = "{\n  \"a\": 1,\n}";

        var result = _sut.Format(invalid);

        Assert.False(result.IsValid);
        Assert.NotNull(result.ErrorMessage);
        Assert.NotNull(result.LineNumber);
    }
}