using DevPayloadPlayground.Core.Models;
using System.Text.Json;

namespace DevPayloadPlayground.Core.Services
{
    public sealed class JsonToolService
    {
        private static readonly JsonSerializerOptions PrettyOptions = new ()
        {
            WriteIndented = true
        };

        private static readonly JsonSerializerOptions MinifyOptions = new()
        {
            WriteIndented = false
        };

        public JsonFormatResult Format(string? rawJson, bool minify = false)
        {
            if (string.IsNullOrWhiteSpace(rawJson))
            {
                return new JsonFormatResult(
                IsValid: false,
                OutputJson: null,
                ErrorMessage: "Paste JSON to format or validate.",
                LineNumber: null,
                BytePositionInLine: null);
            }
            try
            {
                using var doc = JsonDocument.Parse(rawJson);
                var options = minify ? MinifyOptions : PrettyOptions;
                var formatted = JsonSerializer.Serialize(doc.RootElement, options);

                return new JsonFormatResult(
                    IsValid: true,
                    OutputJson: formatted,
                    ErrorMessage: null,
                    LineNumber: null,
                    BytePositionInLine: null
                );
            }
            catch (JsonException ex)
            {
                return new JsonFormatResult(
                    IsValid: false,
                    OutputJson: null,
                    ErrorMessage: ex.Message,
                    LineNumber: ex.LineNumber,
                    BytePositionInLine: ex.BytePositionInLine
                );
            }
        }
    }
}