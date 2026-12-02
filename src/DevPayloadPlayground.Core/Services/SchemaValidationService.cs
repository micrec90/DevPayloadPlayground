using DevPayloadPlayground.Core.Models;
using System.Text.Json;
using Json.Schema;

namespace DevPayloadPlayground.Core.Services
{
    public sealed class SchemaValidationService
    {
        public SchemaValidationResult Validate(string? schemaJson, string? payloadJson)
        {
            if (string.IsNullOrWhiteSpace(schemaJson))
            {
                return Fail("Provide a JSON Schema to validate against.");
            }

            if (string.IsNullOrWhiteSpace(payloadJson))
            {
                return Fail("Provide a JSON payload to validate.");
            }

            JsonSchema schema;
            try
            {
                schema = JsonSchema.FromText(schemaJson);
            }
            catch (Exception ex)
            {
                return Fail($"Invalid JSON Schema: {ex.Message}");
            }

            JsonElement payloadRoot;
            try
            {
                using var doc = JsonDocument.Parse(payloadJson);
                payloadRoot = doc.RootElement.Clone();
            }
            catch (JsonException ex)
            {
                return Fail($"Invalid JSON payload syntax: {ex.Message}");
            }

            var evaluation = schema.Evaluate(payloadRoot, new EvaluationOptions
            {
                OutputFormat = OutputFormat.List
            });

            if (evaluation.IsValid)
            {
                return new SchemaValidationResult(
                    IsValid: true,
                    FatalError: null,
                    Errors: Array.Empty<SchemaValidationError>()
                );
            }

            var errors = new List<SchemaValidationError>();
            CollectErrors(evaluation, errors);

            if (errors.Count == 0)
            {
                errors.Add(new SchemaValidationError(
                    InstanceLocation: evaluation.InstanceLocation.ToString(),
                    SchemaLocation: evaluation.SchemaLocation.ToString(),
                    Message: "Payload did not satisfy the JSON Schema."
                ));
            }

            return new SchemaValidationResult(
                IsValid: false,
                FatalError: null,
                Errors: errors
            );
        }

        private static void CollectErrors(EvaluationResults result, List<SchemaValidationError> errors)
        {
            if (!result.IsValid && result.Errors is { Count: > 0 })
            {
                foreach (var kvp in result.Errors)
                {
                    errors.Add(new SchemaValidationError(
                        InstanceLocation: string.IsNullOrEmpty(result.InstanceLocation.ToString()) ? "/" : result.InstanceLocation.ToString(),
                        SchemaLocation: result.SchemaLocation.ToString(),
                        Message: $"{kvp.Key}: {kvp.Value}"
                    ));
                }
            }
            
            if (result.Details is { Count: > 0 })
            {
                foreach (var detail in result.Details)
                {
                    if (!detail.IsValid)
                        CollectErrors(detail, errors);
                }
            }
        }

        private static SchemaValidationResult Fail(string message) => new(false, message, Array.Empty<SchemaValidationError>());
    }
}
