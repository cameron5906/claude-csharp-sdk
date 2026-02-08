using System.Reflection;
using ClaudeCode.SDK.Tools.Http;

namespace ClaudeCode.SDK.Tools;

/// <summary>
/// Top-level fluent API combining tool registry and permissions.
/// </summary>
public sealed class ClaudeToolsBuilder
{
    private readonly ToolRegistry _registry = new();
    private readonly ToolPermissionsBuilder _permissionsBuilder = new();
    private readonly List<HttpToolDefinition> _httpTools = [];

    public ClaudeToolsBuilder AddToolsFromAssembly(Assembly assembly)
    {
        _registry.AddToolsFromAssembly(assembly);
        return this;
    }

    public ClaudeToolsBuilder AddToolsFrom<T>()
    {
        _registry.AddToolsFromType<T>();
        return this;
    }

    public ClaudeToolsBuilder AddToolsFrom(Type type)
    {
        _registry.AddToolsFromType(type);
        return this;
    }

    public ClaudeToolsBuilder AddTool(string name, string description, Delegate handler)
    {
        _registry.AddTool(name, description, handler);
        return this;
    }

    public ClaudeToolsBuilder AddHttpTool(Action<HttpToolBuilder> configure)
    {
        var builder = new HttpToolBuilder();
        configure(builder);
        _httpTools.Add(builder.Build());
        return this;
    }

    public ClaudeToolsBuilder ConfigurePermissions(Action<ToolPermissionsBuilder> configure)
    {
        configure(_permissionsBuilder);
        return this;
    }

    internal ToolRegistry GetRegistry() => _registry;
    internal ToolPermissions GetPermissions() => _permissionsBuilder.Build();
    internal IReadOnlyList<HttpToolDefinition> GetHttpTools() => _httpTools.AsReadOnly();
}
