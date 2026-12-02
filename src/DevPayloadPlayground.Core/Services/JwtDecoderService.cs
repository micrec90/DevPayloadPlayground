using DevPayloadPlayground.Core.Models;
using System.Text.Json;

namespace DevPayloadPlayground.Core.Services
{
    public sealed class JwtDecoderService
    {
        private static readonly JsonSerializerOptions PrettyOptions = new()
        {
            WriteIndented = true
        };

        public JwtDecodeResult? Decode(string? token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return Fail("Paste a JWT token to inspect its header and payload.");

            var parts = token.Split('.');
            if (parts.Length is not (2 or 3))
                return Fail("Expected a JWT with 3 dot-separated segments (header.payload.signature).");

            try
            {
                var headerRaw = DecodeBase64Url(parts[0]);
                var payloadRaw = DecodeBase64Url(parts[1]);

                var headerPretty = FormatJsonIfPossible(headerRaw);
                var payloadPretty = FormatJsonIfPossible(payloadRaw);

                using var doc = JsonDocument.Parse(payloadRaw);
                var root = doc.RootElement;

                var iat = TryGetUnixTime(root, "iat");
                var nbf = TryGetUnixTime(root, "nbf");
                var exp = TryGetUnixTime(root, "exp");

                bool? isExpired = exp.HasValue ? exp.Value <= DateTimeOffset.UtcNow : null;

                return new JwtDecodeResult(
                    IsSuccess: true,
                    ErrorMessage: null,
                    HeaderJson: headerPretty,
                    PayloadJson: payloadPretty,
                    IssuedAt: iat,
                    NotBefore: nbf,
                    ExpiresAt: exp,
                    IsExpired: isExpired);
            }
            catch (FormatException)
            {
                return Fail("Invalid Base64Url encoding in the JWT header or payload.");
            }
            catch (JsonException)
            {
                return Fail("Decoded JWT segment is not valid JSON.");
            }
        }
        private static JwtDecodeResult Fail(string message) => new(false, message, null, null, null, null, null, null);

        private static string DecodeBase64Url(string base64Url)
        {
            var base64 = base64Url.Replace('-', '+').Replace('_', '/');
            switch (base64.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }
            var bytes = Convert.FromBase64String(base64);
            return System.Text.Encoding.UTF8.GetString(bytes);
        }

        private static string FormatJsonIfPossible(string json)
        {
            using var doc = JsonDocument.Parse(json);
            return JsonSerializer.Serialize(doc.RootElement, PrettyOptions);
        }

        private static DateTimeOffset? TryGetUnixTime(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out var prop))
                return null;

            if (prop.ValueKind == JsonValueKind.Number && prop.TryGetInt64(out var seconds))
                return DateTimeOffset.FromUnixTimeSeconds(seconds);

            return null;
        }
    }
}