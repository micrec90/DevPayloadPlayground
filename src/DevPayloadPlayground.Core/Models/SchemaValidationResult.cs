namespace DevPayloadPlayground.Core.Models
{
    public sealed record SchemaValidationError
    (
        string InstanceLocation,
        string SchemaLocation,
        string Message
    );

    public sealed record SchemaValidationResult
    (
        bool IsValid,
        string? FatalError,
        IReadOnlyList<SchemaValidationError> Errors
    );
}
