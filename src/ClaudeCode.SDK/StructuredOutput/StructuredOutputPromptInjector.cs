namespace ClaudeCode.SDK.StructuredOutput;

/// <summary>
/// Generates system prompt instructions for structured JSON output.
/// Used as belt-and-suspenders alongside --json-schema, and as primary strategy on retry.
/// </summary>
public static class StructuredOutputPromptInjector
{
    public static string GeneratePromptSuffix(string jsonSchema, Type targetType)
    {
        return $"""

            IMPORTANT: You MUST respond with ONLY a valid JSON object that exactly matches the following JSON Schema. Do not include any other text, markdown formatting, or code blocks. Output ONLY the raw JSON.

            Target type: {targetType.Name}
            JSON Schema:
            {jsonSchema}

            Remember: Output ONLY valid JSON matching the schema above. No other text.
            """;
    }
}
