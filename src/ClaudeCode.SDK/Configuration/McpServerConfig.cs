namespace ClaudeCode.SDK.Configuration;

public sealed class McpServerConfig
{
    public required string Name { get; set; }
    public McpTransportType TransportType { get; set; } = McpTransportType.Stdio;

    // Stdio transport
    public string? Command { get; set; }
    public List<string> Arguments { get; set; } = [];

    // SSE/Streamable HTTP transport
    public string? Url { get; set; }

    // Common
    public Dictionary<string, string> EnvironmentVariables { get; set; } = [];
    public Dictionary<string, string> Headers { get; set; } = [];
}

public enum McpTransportType
{
    Stdio,
    Sse,
    StreamableHttp
}
