using DevPayloadPlayground.Core.Services;

namespace DevPayloadPlayground.Core.Tests;

public sealed class RegexToolServiceTests
{
    private readonly RegexToolService _sut = new();

    [Fact]
    public void Evaluate_NamedGroupsAndIgnoreCase_ExtractsMatchesAndGroups()
    {
        var result = _sut.Evaluate(
            pattern: @"(?<key>[a-z]+)=(?<val>\d+)",
            inputText: "FOO=42 bar=99",
            ignoreCase: true);

        Assert.True(result.IsSuccess);
        Assert.False(result.TimedOut);
        Assert.Equal(2, result.Matches.Count);

        var first = result.Matches[0];
        Assert.Equal("FOO=42", first.Value);
        Assert.Contains(first.Groups, g => g.Name == "key" && g.Value == "FOO");
        Assert.Contains(first.Groups, g => g.Name == "val" && g.Value == "42");
    }

    [Fact]
    public void Evaluate_InvalidRegexPattern_ReturnsFailure()
    {
        var result = _sut.Evaluate("[unclosed", "some text");

        Assert.False(result.IsSuccess);
        Assert.False(result.TimedOut);
        Assert.NotNull(result.ErrorMessage);
    }
}