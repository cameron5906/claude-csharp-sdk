using System.Text.Json;

namespace ClaudeCode.SDK.Tools.Server;

/// <summary>
/// Generates temporary MCP config JSON files for tool server registration.
/// </summary>
public static class McpConfigGenerator
{
    /// <summary>
    /// Generates an MCP config file that points to the current executable as an MCP server.
    /// Returns the path to the generated temp config file.
    /// </summary>
    public static string GenerateConfigFile(string serverName, string executablePath, string[]? additionalArgs = null)
    {
        var args = new List<string> { "--claude-mcp-serve" };
        if (additionalArgs is not null)
            args.AddRange(additionalArgs);

        var config = new Dictionary<string, object>
        {
            ["mcpServers"] = new Dictionary<string, object>
            {
                [serverName] = new Dictionary<string, object>
                {
                    ["command"] = executablePath,
                    ["args"] = args,
                }
            }
        };

        var tempPath = Path.Combine(Path.GetTempPath(), "claudecode-sdk", $"mcp-{Guid.NewGuid():N}.json");
        Directory.CreateDirectory(Path.GetDirectoryName(tempPath)!);

        File.WriteAllText(tempPath, JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true }));

        return tempPath;
    }
}
