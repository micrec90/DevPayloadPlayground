namespace DevPayloadPlayground.Core.Models
{
    public sealed record RegexCaptureGroupItem
    (
        string Name,
        string Value,
        int Index,
        int Length,
        bool Success
    );

    public sealed record RegexMatchItem
    (
        int MatchNumber,
        string Value,
        int Index,
        int Length,
        IReadOnlyList<RegexCaptureGroupItem> Groups
    );

    public sealed record RegexTestResult
    (
        bool IsSuccess,
        string? ErrorMessage,
        bool TimedOut,
        IReadOnlyList<RegexMatchItem> Matches
    );
}
