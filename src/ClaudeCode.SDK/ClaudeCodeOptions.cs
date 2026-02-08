using ClaudeCode.SDK.Configuration;
using ClaudeCode.SDK.StructuredOutput;

namespace ClaudeCode.SDK;

public sealed class ClaudeCodeOptions
{
    // Execution
    public string? ClaudePath { get; set; }
    public string? WorkingDirectory { get; set; }
    public List<string> AdditionalDirectories { get; set; } = [];

    // Model
    public string? Model { get; set; }
    public string? FallbackModel { get; set; }
    public string? Betas { get; set; }

    // System Prompt
    public string? SystemPrompt { get; set; }
    public string? SystemPromptFile { get; set; }
    public string? AppendSystemPrompt { get; set; }
    public string? AppendSystemPromptFile { get; set; }

    // Permissions
    public PermissionMode? PermissionMode { get; set; }
    public List<string> AllowedTools { get; set; } = [];
    public List<string> DisallowedTools { get; set; } = [];
    public List<string> RestrictToTools { get; set; } = [];
    public bool DangerouslySkipPermissions { get; set; }
    public string? PermissionPromptTool { get; set; }

    // Execution Control
    public int? MaxTurns { get; set; }
    public decimal? MaxBudgetUsd { get; set; }

    // Session
    public bool NoSessionPersistence { get; set; }

    // MCP
    public List<string> McpConfigPaths { get; set; } = [];
    public bool StrictMcpConfig { get; set; }

    // Browser
    public bool? ChromeEnabled { get; set; }

    // Agents
    public Dictionary<string, AgentDefinition>? Agents { get; set; }
    public string? Agent { get; set; }

    // Output
    public bool Verbose { get; set; }

    // Misc
    public List<string> PluginDirectories { get; set; } = [];
    public bool DisableSlashCommands { get; set; }
    public string? SettingsPath { get; set; }
    public List<string>? SettingSources { get; set; }

    // Environment
    public Dictionary<string, string> EnvironmentVariables { get; set; } = [];

    // Structured Output defaults
    public StructuredOutputOptions StructuredOutput { get; set; } = new();

    /// <summary>
    /// Creates a deep copy of these options for per-session override.
    /// </summary>
    public ClaudeCodeOptions Clone()
    {
        return new ClaudeCodeOptions
        {
            ClaudePath = ClaudePath,
            WorkingDirectory = WorkingDirectory,
            AdditionalDirectories = [..AdditionalDirectories],
            Model = Model,
            FallbackModel = FallbackModel,
            Betas = Betas,
            SystemPrompt = SystemPrompt,
            SystemPromptFile = SystemPromptFile,
            AppendSystemPrompt = AppendSystemPrompt,
            AppendSystemPromptFile = AppendSystemPromptFile,
            PermissionMode = PermissionMode,
            AllowedTools = [..AllowedTools],
            DisallowedTools = [..DisallowedTools],
            RestrictToTools = [..RestrictToTools],
            DangerouslySkipPermissions = DangerouslySkipPermissions,
            PermissionPromptTool = PermissionPromptTool,
            MaxTurns = MaxTurns,
            MaxBudgetUsd = MaxBudgetUsd,
            NoSessionPersistence = NoSessionPersistence,
            McpConfigPaths = [..McpConfigPaths],
            StrictMcpConfig = StrictMcpConfig,
            ChromeEnabled = ChromeEnabled,
            Agents = Agents is not null ? new Dictionary<string, AgentDefinition>(Agents) : null,
            Agent = Agent,
            Verbose = Verbose,
            PluginDirectories = [..PluginDirectories],
            DisableSlashCommands = DisableSlashCommands,
            SettingsPath = SettingsPath,
            SettingSources = SettingSources is not null ? [..SettingSources] : null,
            EnvironmentVariables = new Dictionary<string, string>(EnvironmentVariables),
            StructuredOutput = new StructuredOutputOptions
            {
                UseJsonSchemaFlag = StructuredOutput.UseJsonSchemaFlag,
                AlwaysInjectPromptInstructions = StructuredOutput.AlwaysInjectPromptInstructions,
                MaxRetries = StructuredOutput.MaxRetries,
                JsonSerializerOptions = StructuredOutput.JsonSerializerOptions,
            },
        };
    }
}
