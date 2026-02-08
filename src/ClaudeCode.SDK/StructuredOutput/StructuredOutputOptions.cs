using System.Text.Json;

namespace ClaudeCode.SDK.StructuredOutput;

public sealed class StructuredOutputOptions
{
    public bool UseJsonSchemaFlag { get; set; } = true;
    public bool AlwaysInjectPromptInstructions { get; set; } = true;
    public int MaxRetries { get; set; } = 1;
    public JsonSerializerOptions? JsonSerializerOptions { get; set; }
}
