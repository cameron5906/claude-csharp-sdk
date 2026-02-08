using System.Runtime.CompilerServices;
using ClaudeCode.SDK.Configuration;
using ClaudeCode.SDK.Files;
using ClaudeCode.SDK.Process;
using ClaudeCode.SDK.StructuredOutput;
using ClaudeCode.SDK.StructuredOutput.Schema;
using ClaudeCode.SDK.Tools;
using ClaudeCode.SDK.Tools.Server;

namespace ClaudeCode.SDK.Sessions;

/// <summary>
/// Fluent builder that configures and starts a session.
/// Supports Task-awaitable pattern via GetAwaiter().
/// </summary>
public sealed class ClaudeSessionBuilder
{
    private readonly ICliExecutor _executor;
    private readonly IJsonSchemaGenerator _schemaGenerator;
    private readonly ClaudeCodeOptions _options;
    private readonly ClaudeSessionData? _existingSession;

    private readonly List<ClaudeFile> _files = [];
    private ClaudeToolsBuilder? _toolsBuilder;
    private bool _interactive;

    internal ClaudeSessionBuilder(
        ICliExecutor executor,
        IJsonSchemaGenerator schemaGenerator,
        ClaudeCodeOptions options,
        ClaudeSessionData? existingSession = null)
    {
        _executor = executor;
        _schemaGenerator = schemaGenerator;
        _options = options.Clone();
        _existingSession = existingSession;
    }

    public ClaudeSessionBuilder WithModel(ModelAlias alias)
    {
        _options.Model = alias.ToModelString();
        return this;
    }

    public ClaudeSessionBuilder WithModel(string model)
    {
        _options.Model = model;
        return this;
    }

    public ClaudeSessionBuilder WithChromeBrowsing()
    {
        _options.ChromeEnabled = true;
        return this;
    }

    public ClaudeSessionBuilder WithSystemPrompt(string prompt)
    {
        _options.SystemPrompt = prompt;
        return this;
    }

    public ClaudeSessionBuilder WithAppendSystemPrompt(string prompt)
    {
        _options.AppendSystemPrompt = prompt;
        return this;
    }

    public ClaudeSessionBuilder WithMaxTurns(int maxTurns)
    {
        _options.MaxTurns = maxTurns;
        return this;
    }

    public ClaudeSessionBuilder WithMaxBudget(decimal maxBudgetUsd)
    {
        _options.MaxBudgetUsd = maxBudgetUsd;
        return this;
    }

    public ClaudeSessionBuilder WithPermissions(Action<ToolPermissionsBuilder> configure)
    {
        var builder = new ToolPermissionsBuilder();
        configure(builder);
        var perms = builder.Build();

        if (perms.AllowedTools.Count > 0)
            _options.AllowedTools.AddRange(perms.AllowedTools);
        if (perms.DeniedTools.Count > 0)
            _options.DisallowedTools.AddRange(perms.DeniedTools);

        return this;
    }

    public ClaudeSessionBuilder WithPermissionMode(PermissionMode mode)
    {
        _options.PermissionMode = mode;
        return this;
    }

    public ClaudeSessionBuilder WithWorkingDirectory(string directory)
    {
        _options.WorkingDirectory = directory;
        return this;
    }

    public ClaudeSessionBuilder WithFiles(params ClaudeFile[] files)
    {
        _files.AddRange(files);
        return this;
    }

    public ClaudeSessionBuilder WithFiles(FileCollection files)
    {
        _files.AddRange(files);
        return this;
    }

    public ClaudeSessionBuilder WithTools(Action<ClaudeToolsBuilder> configure)
    {
        _toolsBuilder ??= new ClaudeToolsBuilder();
        configure(_toolsBuilder);
        return this;
    }

    public ClaudeSessionBuilder WithMcpConfig(string path)
    {
        _options.McpConfigPaths.Add(path);
        return this;
    }

    public ClaudeSessionBuilder WithEnvironment(string key, string value)
    {
        _options.EnvironmentVariables[key] = value;
        return this;
    }

    public ClaudeSessionBuilder WithWebSearch()
    {
        _options.AllowedTools.Add("WebSearch");
        return this;
    }

    public ClaudeSessionBuilder WithVerbose()
    {
        _options.Verbose = true;
        return this;
    }

    public ClaudeSessionBuilder WithNoSessionPersistence()
    {
        _options.NoSessionPersistence = true;
        return this;
    }

    /// <summary>
    /// Opt into persistent process mode (lower latency for rapid multi-turn).
    /// </summary>
    public ClaudeSessionBuilder Interactive()
    {
        _interactive = true;
        return this;
    }

    /// <summary>
    /// Build and start the session.
    /// </summary>
    public async Task<IClaudeSession> StartAsync(CancellationToken ct = default)
    {
        var sessionData = _existingSession ?? new ClaudeSessionData
        {
            SessionId = Guid.NewGuid().ToString("N"),
            WorkingDirectory = _options.WorkingDirectory,
        };

        // Stage files
        FileStagingDirectory? staging = null;
        if (_files.Count > 0)
        {
            staging = await FileStagingDirectory.CreateAsync(_files, ct);
            _options.AdditionalDirectories.Add(staging.Path);
        }

        // Set up MCP tool server if tools configured
        McpToolServer? mcpServer = null;
        if (_toolsBuilder is not null)
        {
            var registry = _toolsBuilder.GetRegistry();
            var tools = registry.GetRegisteredTools();

            if (tools.Count > 0)
            {
                mcpServer = McpToolServer.Create();
                _options.McpConfigPaths.Add(mcpServer.ConfigPath);
            }

            // Apply tool permissions
            var permissions = _toolsBuilder.GetPermissions();
            if (permissions.AllowedTools.Count > 0)
                _options.AllowedTools.AddRange(permissions.AllowedTools);
            if (permissions.DeniedTools.Count > 0)
                _options.DisallowedTools.AddRange(permissions.DeniedTools);
        }

        var pipeline = new StructuredOutputPipeline(_schemaGenerator, _options.StructuredOutput);

        if (_interactive)
        {
            var interactiveArgs = CommandLineBuilder.BuildInteractiveArguments(_options, sessionData.SessionId);
            var claudePath = _options.ClaudePath ?? "claude";
            var interactiveExecutor = new InteractiveCliExecutor(
                claudePath,
                interactiveArgs,
                _options.EnvironmentVariables.Count > 0 ? _options.EnvironmentVariables : null);

            await interactiveExecutor.EnsureStartedAsync(ct);

            return new InteractiveClaudeSession(
                interactiveExecutor, _options, pipeline, sessionData, staging, mcpServer);
        }

        return new ClaudeSession(
            _executor, _options, pipeline, sessionData, staging, mcpServer);
    }

    /// <summary>
    /// Enables await on the builder directly: await claude.Session().WithChromeBrowsing()
    /// </summary>
    public TaskAwaiter<IClaudeSession> GetAwaiter() => StartAsync().GetAwaiter();
}
