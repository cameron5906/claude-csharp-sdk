using System.Text.Json.Serialization;

namespace ClaudeCode.SDK.Configuration;

public sealed class AgentDefinition
{
    [JsonPropertyName("description")]
    public required string Description { get; set; }

    [JsonPropertyName("prompt")]
    public required string Prompt { get; set; }

    [JsonPropertyName("tools")]
    public List<string>? Tools { get; set; }

    [JsonPropertyName("model")]
    public string? Model { get; set; }

    [JsonPropertyName("maxTurns")]
    public int? MaxTurns { get; set; }
}
