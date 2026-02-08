using System.Reflection;

namespace ClaudeCode.SDK.Tools;

public interface IToolRegistry
{
    IToolRegistry AddToolsFromAssembly(Assembly assembly);
    IToolRegistry AddToolsFromType<T>();
    IToolRegistry AddToolsFromType(Type type);
    IToolRegistry AddTool(string name, string description, Delegate handler);
    IReadOnlyList<ToolDefinition> GetRegisteredTools();
}
