namespace DevPayloadPlayground.Core.Models
{
    public sealed record JwtDecodeResult
    (
        bool IsSuccess,
        string? ErrorMessage,
        string? HeaderJson,
        string? PayloadJson,
        DateTimeOffset? IssuedAt,
        DateTimeOffset? NotBefore,
        DateTimeOffset? ExpireAt,
        bool? IsExpired
    );
}
