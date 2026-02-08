using System.Text.Json.Serialization;

namespace ClaudeCode.SDK.Sessions;

public sealed class ClaudeSessionData
{
    [JsonPropertyName("sessionId")]
    public string SessionId { get; set; } = "";

    [JsonPropertyName("sessionName")]
    public string? SessionName { get; set; }

    [JsonPropertyName("workingDirectory")]
    public string? WorkingDirectory { get; set; }

    [JsonPropertyName("metadata")]
    public Dictionary<string, string> Metadata { get; set; } = [];
}
