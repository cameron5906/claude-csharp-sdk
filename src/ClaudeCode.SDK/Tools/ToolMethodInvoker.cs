using System.Text.Json;
using ClaudeCode.SDK.Exceptions;

namespace ClaudeCode.SDK.Tools;

/// <summary>
/// Invokes tool methods: deserializes JSON args, resolves parameters, handles sync/async.
/// </summary>
public static class ToolMethodInvoker
{
    public static async Task<object?> InvokeAsync(
        ToolDefinition tool,
        Dictionary<string, JsonElement> arguments,
        IServiceProvider? serviceProvider,
        CancellationToken ct)
    {
        try
        {
            object? instance = null;

            if (tool.Handler is not null)
            {
                instance = tool.Handler.Target;
            }
            else if (tool.Method is not null && !tool.Method.IsStatic)
            {
                instance = serviceProvider?.GetService(tool.DeclaringType!)
                           ?? Activator.CreateInstance(tool.DeclaringType!);
            }

            var method = tool.Handler?.Method ?? tool.Method
                ?? throw new ClaudeToolException(tool.Name, "No method to invoke");

            var methodParams = method.GetParameters();
            var invokeArgs = new object?[methodParams.Length];

            for (int i = 0; i < methodParams.Length; i++)
            {
                var param = methodParams[i];

                if (param.ParameterType == typeof(CancellationToken))
                {
                    invokeArgs[i] = ct;
                    continue;
                }

                if (arguments.TryGetValue(param.Name ?? "", out var jsonValue))
                {
                    invokeArgs[i] = jsonValue.Deserialize(param.ParameterType);
                }
                else if (param.HasDefaultValue)
                {
                    invokeArgs[i] = param.DefaultValue;
                }
                else if (serviceProvider?.GetService(param.ParameterType) is { } service)
                {
                    invokeArgs[i] = service;
                }
                else
                {
                    invokeArgs[i] = param.ParameterType.IsValueType
                        ? Activator.CreateInstance(param.ParameterType)
                        : null;
                }
            }

            var result = method.Invoke(instance ?? tool.Handler?.Target, invokeArgs);

            // Handle async methods
            if (result is Task task)
            {
                await task;

                // Get result from Task<T>
                var taskType = task.GetType();
                if (taskType.IsGenericType)
                {
                    var resultProperty = taskType.GetProperty("Result");
                    return resultProperty?.GetValue(task);
                }

                return null;
            }

            if (result is ValueTask valueTask)
            {
                await valueTask;
                return null;
            }

            // Handle ValueTask<T>
            if (result is not null)
            {
                var resultType = result.GetType();
                if (resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(ValueTask<>))
                {
                    var asTask = (Task)resultType.GetMethod("AsTask")!.Invoke(result, null)!;
                    await asTask;
                    var resultProperty = asTask.GetType().GetProperty("Result");
                    return resultProperty?.GetValue(asTask);
                }
            }

            return result;
        }
        catch (Exception ex) when (ex is not ClaudeToolException)
        {
            throw new ClaudeToolException(tool.Name, $"Failed to invoke tool: {ex.Message}", ex);
        }
    }
}
