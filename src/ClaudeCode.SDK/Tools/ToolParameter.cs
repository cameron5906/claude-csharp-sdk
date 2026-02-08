namespace ClaudeCode.SDK.Tools;

public sealed class ToolParameter
{
    public required string Name { get; init; }
    public required string Type { get; init; }
    public string? Description { get; init; }
    public bool Required { get; init; } = true;
    public Type ClrType { get; init; } = typeof(string);
}
