namespace ClaudeCode.SDK.Tools.Server;

/// <summary>
/// Bridges the tool registry with Claude Code via MCP protocol.
/// Generates temp config file and manages lifecycle.
/// </summary>
public sealed class McpToolServer : IAsyncDisposable
{
    private readonly string _configPath;
    private bool _disposed;

    public string ConfigPath => _configPath;

    private McpToolServer(string configPath)
    {
        _configPath = configPath;
    }

    /// <summary>
    /// Creates an MCP tool server configuration pointing to the current process.
    /// </summary>
    public static McpToolServer Create(string serverName = "claudecode-sdk-tools")
    {
        var executablePath = Environment.ProcessPath
            ?? throw new InvalidOperationException("Cannot determine current executable path");

        var configPath = McpConfigGenerator.GenerateConfigFile(serverName, executablePath);
        return new McpToolServer(configPath);
    }

    /// <summary>
    /// Creates an MCP tool server configuration pointing to a specific executable.
    /// </summary>
    public static McpToolServer Create(string serverName, string executablePath, string[]? additionalArgs = null)
    {
        var configPath = McpConfigGenerator.GenerateConfigFile(serverName, executablePath, additionalArgs);
        return new McpToolServer(configPath);
    }

    public ValueTask DisposeAsync()
    {
        if (_disposed) return ValueTask.CompletedTask;
        _disposed = true;

        try
        {
            if (File.Exists(_configPath))
                File.Delete(_configPath);
        }
        catch
        {
            // Best effort cleanup
        }

        return ValueTask.CompletedTask;
    }
}
