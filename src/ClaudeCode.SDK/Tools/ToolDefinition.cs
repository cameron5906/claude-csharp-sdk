using System.Reflection;

namespace ClaudeCode.SDK.Tools;

public sealed class ToolDefinition
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public bool RequiresConfirmation { get; init; }
    public IReadOnlyList<ToolParameter> Parameters { get; init; } = [];

    // For reflection-based invocation
    internal MethodInfo? Method { get; init; }
    internal object? Instance { get; init; }
    internal Delegate? Handler { get; init; }
    internal Type? DeclaringType { get; init; }
}
