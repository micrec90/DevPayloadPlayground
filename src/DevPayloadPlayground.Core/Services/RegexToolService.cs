using DevPayloadPlayground.Core.Models;
using System.Text.RegularExpressions;

namespace DevPayloadPlayground.Core.Services
{
    public sealed class RegexToolService
    {
        private static readonly TimeSpan DefaultMatchTimeout = TimeSpan.FromMilliseconds(500);

        public RegexTestResult Evaluate(
            string? pattern,
            string? inputText,
            bool ignoreCase = false,
            bool multiline = false,
            bool singleline = false)
        {
            if (string.IsNullOrEmpty(pattern))
            {
                return new RegexTestResult(
                    IsSuccess: false,
                    ErrorMessage: "Enter a regular expression pattern.",
                    TimedOut: false,
                    Matches: Array.Empty<RegexMatchItem>()
                );
            }

            if (string.IsNullOrEmpty(inputText))
            {
                return new RegexTestResult(
                    IsSuccess: true,
                    ErrorMessage: null,
                    TimedOut: false,
                    Matches: Array.Empty<RegexMatchItem>()
                );
            }

            var options = RegexOptions.None;
            if (ignoreCase)
                options |= RegexOptions.IgnoreCase;
            if (multiline)
                options |= RegexOptions.Multiline;
            if (singleline)
                options |= RegexOptions.Singleline;

            try
            {
                var regex = new Regex(pattern, options, DefaultMatchTimeout);
                var matchCollection = regex.Matches(inputText);

                var items = new List<RegexMatchItem>(matchCollection.Count);
                for (var i = 0; i < matchCollection.Count; i++)
                {
                    var m = matchCollection[i];
                    var groups = new List<RegexCaptureGroupItem>(m.Groups.Count);

                    for (var gIndex = 0; gIndex < m.Groups.Count; gIndex++)
                    {
                        var g = m.Groups[gIndex];
                        var groupName = regex.GroupNameFromNumber(gIndex);
                        groups.Add(new RegexCaptureGroupItem(
                            Name: string.IsNullOrEmpty(groupName) ? gIndex.ToString() : groupName,
                            Value: g.Value,
                            Index: g.Index,
                            Length: g.Length,
                            Success: g.Success
                        ));
                    }

                    items.Add(new RegexMatchItem(
                        MatchNumber: i + 1,
                        Value: m.Value,
                        Index: m.Index,
                        Length: m.Length,
                        Groups: groups
                    ));
                }

                return new RegexTestResult(
                    IsSuccess: true,
                    ErrorMessage: null,
                    TimedOut: false,
                    Matches: items
                );
            }
            catch (RegexMatchTimeoutException)
            {
                return new RegexTestResult(
                    IsSuccess: false,
                    ErrorMessage: $"Regex evaluation timed out after {DefaultMatchTimeout.TotalMilliseconds} ms.",
                    TimedOut: true,
                    Matches: Array.Empty<RegexMatchItem>()
                );
            }
            catch (RegexParseException ex)
            {
                return new RegexTestResult(
                    IsSuccess: false,
                    ErrorMessage: $"Invalid regex pattern: {ex.Message}",
                    TimedOut: false,
                    Matches: Array.Empty<RegexMatchItem>()
                );
            }
        }
    }
}
