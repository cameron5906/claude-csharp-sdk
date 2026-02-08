using System.Reflection;

namespace ClaudeCode.SDK.Tools;

public sealed class ToolRegistry : IToolRegistry
{
    private readonly List<ToolDefinition> _tools = [];

    public IToolRegistry AddToolsFromAssembly(Assembly assembly)
    {
        foreach (var type in assembly.GetExportedTypes())
        {
            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                .Where(m => m.GetCustomAttribute<ClaudeToolAttribute>() is not null);

            foreach (var method in methods)
            {
                AddToolFromMethod(method, type);
            }
        }

        return this;
    }

    public IToolRegistry AddToolsFromType<T>() => AddToolsFromType(typeof(T));

    public IToolRegistry AddToolsFromType(Type type)
    {
        var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
            .Where(m => m.GetCustomAttribute<ClaudeToolAttribute>() is not null);

        foreach (var method in methods)
        {
            AddToolFromMethod(method, type);
        }

        return this;
    }

    public IToolRegistry AddTool(string name, string description, Delegate handler)
    {
        var method = handler.Method;
        var parameters = BuildParameters(method);

        _tools.Add(new ToolDefinition
        {
            Name = name,
            Description = description,
            Parameters = parameters,
            Handler = handler,
            Method = method,
        });

        return this;
    }

    public IReadOnlyList<ToolDefinition> GetRegisteredTools() => _tools.AsReadOnly();

    private void AddToolFromMethod(MethodInfo method, Type declaringType)
    {
        var attr = method.GetCustomAttribute<ClaudeToolAttribute>()!;
        var name = attr.Name ?? method.Name;
        var description = attr.Description ?? "";
        var parameters = BuildParameters(method);

        _tools.Add(new ToolDefinition
        {
            Name = name,
            Description = description,
            RequiresConfirmation = attr.RequiresConfirmation,
            Parameters = parameters,
            Method = method,
            DeclaringType = declaringType,
        });
    }

    private static List<ToolParameter> BuildParameters(MethodInfo method)
    {
        var parameters = new List<ToolParameter>();

        foreach (var param in method.GetParameters())
        {
            // Skip CancellationToken parameters - they're injected
            if (param.ParameterType == typeof(CancellationToken))
                continue;

            var attr = param.GetCustomAttribute<ClaudeToolParameterAttribute>();
            var jsonType = GetJsonType(param.ParameterType);

            parameters.Add(new ToolParameter
            {
                Name = param.Name ?? $"arg{param.Position}",
                Type = jsonType,
                Description = attr?.Description,
                Required = attr?.Required ?? !param.HasDefaultValue,
                ClrType = param.ParameterType,
            });
        }

        return parameters;
    }

    private static string GetJsonType(Type type)
    {
        var underlying = Nullable.GetUnderlyingType(type) ?? type;

        if (underlying == typeof(string)) return "string";
        if (underlying == typeof(bool)) return "boolean";
        if (underlying == typeof(int) || underlying == typeof(long) ||
            underlying == typeof(short) || underlying == typeof(byte)) return "integer";
        if (underlying == typeof(float) || underlying == typeof(double) ||
            underlying == typeof(decimal)) return "number";
        if (underlying.IsArray || typeof(System.Collections.IEnumerable).IsAssignableFrom(underlying) && underlying != typeof(string))
            return "array";

        return "object";
    }
}
