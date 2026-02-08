using System.Text.Json;
using ClaudeCode.SDK.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace ClaudeCode.SDK.Tools.Server;

/// <summary>
/// Self-host entry point shim for MCP tool serving.
/// Users add this to the top of their Program.cs:
/// <code>
/// if (await ClaudeMcpHost.TryServeAsync(args)) return;
/// </code>
/// </summary>
public static class ClaudeMcpHost
{
    private static IToolRegistry? _toolRegistry;
    private static IServiceProvider? _serviceProvider;

    /// <summary>
    /// Configures the tool registry to use when serving MCP requests.
    /// Call this before TryServeAsync.
    /// </summary>
    public static void Configure(IToolRegistry toolRegistry, IServiceProvider? serviceProvider = null)
    {
        _toolRegistry = toolRegistry;
        _serviceProvider = serviceProvider;
    }

    /// <summary>
    /// If the process was launched with --claude-mcp-serve, starts the MCP stdio server
    /// and blocks until the parent process closes stdin. Returns true if served (caller should exit).
    /// Returns false if not in MCP serve mode (caller should continue normal startup).
    /// </summary>
    public static async Task<bool> TryServeAsync(string[] args, CancellationToken ct = default)
    {
        if (!args.Contains("--claude-mcp-serve"))
            return false;

        var registry = _toolRegistry ?? new ToolRegistry();
        var tools = registry.GetRegisteredTools();

        var services = new ServiceCollection();

        services.AddMcpServer(options =>
        {
            options.ServerInfo = new Implementation
            {
                Name = "claudecode-sdk-tools",
                Version = "0.1.0"
            };
            options.Capabilities = new ServerCapabilities
            {
                Tools = new ToolsCapability()
            };
        })
        .WithStdioServerTransport()
        .WithListToolsHandler((request, cancellationToken) =>
        {
            var toolList = tools.Select(t => new Tool
            {
                Name = t.Name,
                Description = t.Description,
                InputSchema = JsonSerializer.SerializeToElement(BuildInputSchema(t)),
            }).ToList();

            return ValueTask.FromResult(new ListToolsResult { Tools = toolList });
        })
        .WithCallToolHandler(async (request, cancellationToken) =>
        {
            var toolName = request.Params?.Name
                ?? throw new ClaudeToolException("unknown", "No tool name in request");

            var tool = tools.FirstOrDefault(t => t.Name == toolName)
                ?? throw new ClaudeToolException(toolName, $"Tool '{toolName}' not found");

            var arguments = new Dictionary<string, JsonElement>();
            if (request.Params?.Arguments is not null)
            {
                foreach (var kvp in request.Params.Arguments)
                {
                    if (kvp.Value is JsonElement element)
                        arguments[kvp.Key] = element;
                    else
                        arguments[kvp.Key] = JsonSerializer.SerializeToElement(kvp.Value);
                }
            }

            try
            {
                var result = await ToolMethodInvoker.InvokeAsync(
                    tool, arguments, _serviceProvider, cancellationToken);

                var resultText = result switch
                {
                    null => "null",
                    string s => s,
                    _ => JsonSerializer.Serialize(result)
                };

                return new CallToolResponse
                {
                    Content = [new Content { Type = "text", Text = resultText }]
                };
            }
            catch (ClaudeToolException ex)
            {
                return new CallToolResponse
                {
                    IsError = true,
                    Content = [new Content { Type = "text", Text = ex.Message }]
                };
            }
        });

        var sp = services.BuildServiceProvider();
        var server = sp.GetRequiredService<IMcpServer>();

        // Keep the server running until cancellation
        try
        {
            await Task.Delay(Timeout.Infinite, ct);
        }
        catch (OperationCanceledException)
        {
            // Expected shutdown
        }

        return true;
    }

    private static Dictionary<string, object> BuildInputSchema(ToolDefinition tool)
    {
        var properties = new Dictionary<string, object>();
        var required = new List<string>();

        foreach (var param in tool.Parameters)
        {
            var propSchema = new Dictionary<string, object> { ["type"] = param.Type };
            if (param.Description is not null)
                propSchema["description"] = param.Description;

            properties[param.Name] = propSchema;

            if (param.Required)
                required.Add(param.Name);
        }

        var schema = new Dictionary<string, object>
        {
            ["type"] = "object",
            ["properties"] = properties,
        };

        if (required.Count > 0)
            schema["required"] = required;

        return schema;
    }
}
