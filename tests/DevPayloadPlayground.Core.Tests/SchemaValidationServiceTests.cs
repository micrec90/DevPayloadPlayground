using DevPayloadPlayground.Core.Services;

namespace DevPayloadPlayground.Core.Tests;

public sealed class SchemaValidationServiceTests
{
    private readonly SchemaValidationService _sut = new();

    private const string Schema = """
        {
          "type": "object",
          "required": ["name", "age"],
          "properties": {
            "name": { "type": "string", "minLength": 2 },
            "age": { "type": "integer", "minimum": 0 }
          },
          "additionalProperties": false
        }
        """;

    [Fact]
    public void Validate_MatchingPayload_ReturnsValid()
    {
        var payload = """{"name":"Grace","age":30}""";

        var result = _sut.Validate(Schema, payload);

        Assert.True(result.IsValid);
        Assert.Null(result.FatalError);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validate_InvalidPayload_ReturnsValidationErrors()
    {
        var payload = """{"name":"G","age":-1,"extra":true}""";

        var result = _sut.Validate(Schema, payload);

        Assert.False(result.IsValid);
        Assert.Null(result.FatalError);
        Assert.NotEmpty(result.Errors);
    }

    [Fact]
    public void Validate_MalformedSchemaJson_ReturnsFatalError()
    {
        var result = _sut.Validate("{ invalid json", """{"name":"Grace","age":30}""");

        Assert.False(result.IsValid);
        Assert.NotNull(result.FatalError);
    }
}