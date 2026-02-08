namespace ClaudeCode.SDK.Tools.Http;

public sealed class HttpToolDefinition
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required HttpMethod Method { get; init; }
    public required string Endpoint { get; init; }
    public List<ToolParameter> Parameters { get; init; } = [];
    public Dictionary<string, string> Headers { get; init; } = [];
    public string? BodyTemplate { get; init; }
}
