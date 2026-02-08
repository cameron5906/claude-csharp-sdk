using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClaudeCode.SDK.Process;

public sealed class CliStreamEvent
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "";

    [JsonPropertyName("subtype")]
    public string? Subtype { get; set; }

    // For "system" type events
    [JsonPropertyName("session_id")]
    public string? SessionId { get; set; }

    // For "assistant" type events with text_delta subtype
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    // For "result" type events
    [JsonPropertyName("result")]
    public string? Result { get; set; }

    [JsonPropertyName("is_error")]
    public bool IsError { get; set; }

    [JsonPropertyName("duration_ms")]
    public int DurationMs { get; set; }

    [JsonPropertyName("duration_api_ms")]
    public int DurationApiMs { get; set; }

    [JsonPropertyName("num_turns")]
    public int NumTurns { get; set; }

    [JsonPropertyName("total_cost_usd")]
    public decimal TotalCostUsd { get; set; }

    [JsonPropertyName("usage")]
    public CliUsage? Usage { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? ExtensionData { get; set; }
}
