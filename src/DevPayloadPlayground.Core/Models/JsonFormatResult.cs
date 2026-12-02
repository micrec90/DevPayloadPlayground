namespace DevPayloadPlayground.Core.Models
{
    public sealed record JsonFormatResult
    (
        bool IsValid,
        string? OutputJson,
        string? ErrorMessage,
        long? LineNumber,
        long? BytePositionInLine
    );
}
