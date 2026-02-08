using ClaudeCode.SDK.Configuration;
using ClaudeCode.SDK.Process;
using ClaudeCode.SDK.Sessions;
using ClaudeCode.SDK.StructuredOutput;
using ClaudeCode.SDK.StructuredOutput.Schema;
using ClaudeCode.SDK.Tools;
using Microsoft.Extensions.Options;

namespace ClaudeCode.SDK;

public sealed class ClaudeCode : IClaudeCode
{
    private readonly ICliExecutor _executor;
    private readonly IJsonSchemaGenerator _schemaGenerator;
    private readonly ClaudeCodeOptions _options;

    /// <summary>
    /// Creates a new ClaudeCode instance with default settings.
    /// </summary>
    public ClaudeCode()
    {
        _options = new ClaudeCodeOptions();
        _executor = new CliExecutor(_options.ClaudePath ?? "claude");
        _schemaGenerator = new ReflectionSchemaGenerator();
    }

    /// <summary>
    /// Creates a new ClaudeCode instance with dependency-injected services.
    /// </summary>
    public ClaudeCode(ICliExecutor executor, IJsonSchemaGenerator schemaGenerator, IOptions<ClaudeCodeOptions> options)
    {
        _executor = executor;
        _schemaGenerator = schemaGenerator;
        _options = options.Value;
    }

    // Fluent builder methods for global config

    public ClaudeCode WithModel(string model)
    {
        _options.Model = model;
        return this;
    }

    public ClaudeCode WithModel(ModelAlias alias)
    {
        _options.Model = alias.ToModelString();
        return this;
    }

    public ClaudeCode WithWebSearch()
    {
        _options.AllowedTools.Add("WebSearch");
        return this;
    }

    public ClaudeCode WithChromeBrowsing()
    {
        _options.ChromeEnabled = true;
        return this;
    }

    public ClaudeCode WithSystemPrompt(string prompt)
    {
        _options.SystemPrompt = prompt;
        return this;
    }

    public ClaudeCode WithPermissions(Action<ToolPermissionsBuilder> configure)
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

    public ClaudeCode WithPermissionMode(PermissionMode mode)
    {
        _options.PermissionMode = mode;
        return this;
    }

    public ClaudeCode WithMaxBudget(decimal usd)
    {
        _options.MaxBudgetUsd = usd;
        return this;
    }

    public ClaudeCode WithMaxTurns(int turns)
    {
        _options.MaxTurns = turns;
        return this;
    }

    public ClaudeCode WithEnvironment(string key, string value)
    {
        _options.EnvironmentVariables[key] = value;
        return this;
    }

    public ClaudeCode WithMcpServer(McpServerConfig config)
    {
        // For MCP servers defined inline, we need to generate a temp config
        // For simplicity, add config path if user already has one
        return this;
    }

    public ClaudeCode WithMcpConfig(string path)
    {
        _options.McpConfigPaths.Add(path);
        return this;
    }

    public ClaudeCode WithWorkingDirectory(string directory)
    {
        _options.WorkingDirectory = directory;
        return this;
    }

    public ClaudeCode WithVerbose()
    {
        _options.Verbose = true;
        return this;
    }

    // Session factory

    public ClaudeSessionBuilder Session()
    {
        return new ClaudeSessionBuilder(_executor, _schemaGenerator, _options);
    }

    public ClaudeSessionBuilder Session(ClaudeSessionData sessionData)
    {
        return new ClaudeSessionBuilder(_executor, _schemaGenerator, _options, sessionData);
    }

    // One-shot convenience methods

    public async Task<string> AskAsync(string prompt, CancellationToken ct = default)
    {
        await using var session = await Session()
            .WithNoSessionPersistence()
            .StartAsync(ct);

        return await session.AskAsync(prompt, ct);
    }

    public async Task<T> AskAsync<T>(string prompt, CancellationToken ct = default)
    {
        await using var session = await Session()
            .WithNoSessionPersistence()
            .StartAsync(ct);

        return await session.AskAsync<T>(prompt, ct);
    }

    public async Task<ClaudeResponse> Response(string prompt, CancellationToken ct = default)
    {
        await using var session = await Session()
            .WithNoSessionPersistence()
            .StartAsync(ct);

        return await session.Response(prompt, ct);
    }

    public async Task<ClaudeResponse<T>> Response<T>(string prompt, CancellationToken ct = default)
    {
        await using var session = await Session()
            .WithNoSessionPersistence()
            .StartAsync(ct);

        return await session.Response<T>(prompt, ct);
    }
}
