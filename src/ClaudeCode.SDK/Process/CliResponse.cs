using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClaudeCode.SDK.Process;

public sealed class CliResponse
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "";

    [JsonPropertyName("subtype")]
    public string? Subtype { get; set; }

    [JsonPropertyName("is_error")]
    public bool IsError { get; set; }

    [JsonPropertyName("duration_ms")]
    public int DurationMs { get; set; }

    [JsonPropertyName("duration_api_ms")]
    public int DurationApiMs { get; set; }

    [JsonPropertyName("num_turns")]
    public int NumTurns { get; set; }

    [JsonPropertyName("result")]
    public string? Result { get; set; }

    [JsonPropertyName("session_id")]
    public string SessionId { get; set; } = "";

    [JsonPropertyName("total_cost_usd")]
    public decimal TotalCostUsd { get; set; }

    [JsonPropertyName("usage")]
    public CliUsage? Usage { get; set; }

    /// <summary>
    /// Raw JSON element for structured output when --json-schema is used.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? ExtensionData { get; set; }

    public JsonElement? GetStructuredOutput()
    {
        if (ExtensionData is not null && ExtensionData.TryGetValue("structured_output", out var output))
            return output;
        return null;
    }
}

public sealed class CliUsage
{
    [JsonPropertyName("input_tokens")]
    public long InputTokens { get; set; }

    [JsonPropertyName("output_tokens")]
    public long OutputTokens { get; set; }

    [JsonPropertyName("cache_read_tokens")]
    public long CacheReadTokens { get; set; }

    [JsonPropertyName("cache_creation_tokens")]
    public long CacheCreationTokens { get; set; }

    [JsonPropertyName("cost_usd")]
    public decimal CostUsd { get; set; }
}
