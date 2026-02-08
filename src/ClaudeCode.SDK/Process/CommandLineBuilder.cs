using System.Globalization;
using System.Text.Json;
using ClaudeCode.SDK.Configuration;

namespace ClaudeCode.SDK.Process;

/// <summary>
/// Maps ClaudeCodeOptions and per-request overrides into CLI argument arrays.
/// Single source of truth for all CLI flag mappings.
/// </summary>
public static class CommandLineBuilder
{
    public static string[] BuildArguments(
        ClaudeCodeOptions options,
        string prompt,
        OutputFormat outputFormat = OutputFormat.Json,
        string? sessionId = null,
        string? jsonSchema = null,
        string? appendSystemPrompt = null)
    {
        var args = new List<string>();

        // Prompt mode (one-shot)
        args.Add("-p");
        args.Add(prompt);

        // Output format
        args.Add("--output-format");
        args.Add(outputFormat.ToCliFlag());

        // Session
        if (sessionId is not null)
        {
            args.Add("--session-id");
            args.Add(sessionId);
        }

        if (options.NoSessionPersistence)
            args.Add("--no-session-persistence");

        // Model
        if (options.Model is not null)
        {
            args.Add("--model");
            args.Add(options.Model);
        }

        if (options.FallbackModel is not null)
        {
            args.Add("--fallback-model");
            args.Add(options.FallbackModel);
        }

        if (options.Betas is not null)
        {
            args.Add("--betas");
            args.Add(options.Betas);
        }

        // System Prompt
        if (options.SystemPrompt is not null)
        {
            args.Add("--system-prompt");
            args.Add(options.SystemPrompt);
        }

        if (options.SystemPromptFile is not null)
        {
            args.Add("--system-prompt-file");
            args.Add(options.SystemPromptFile);
        }

        if (appendSystemPrompt is not null || options.AppendSystemPrompt is not null)
        {
            var combined = CombinePrompts(options.AppendSystemPrompt, appendSystemPrompt);
            args.Add("--append-system-prompt");
            args.Add(combined);
        }

        if (options.AppendSystemPromptFile is not null)
        {
            args.Add("--append-system-prompt-file");
            args.Add(options.AppendSystemPromptFile);
        }

        // Permissions
        if (options.PermissionMode is not null)
        {
            args.Add("--permission-mode");
            args.Add(options.PermissionMode.Value.ToCliFlag());
        }

        foreach (var tool in options.AllowedTools)
        {
            args.Add("--allowedTools");
            args.Add(tool);
        }

        foreach (var tool in options.DisallowedTools)
        {
            args.Add("--disallowedTools");
            args.Add(tool);
        }

        if (options.RestrictToTools.Count > 0)
        {
            args.Add("--tools");
            args.AddRange(options.RestrictToTools);
        }

        if (options.DangerouslySkipPermissions)
            args.Add("--dangerously-skip-permissions");

        if (options.PermissionPromptTool is not null)
        {
            args.Add("--permission-prompt-tool");
            args.Add(options.PermissionPromptTool);
        }

        // Execution Control
        if (options.MaxTurns is not null)
        {
            args.Add("--max-turns");
            args.Add(options.MaxTurns.Value.ToString(CultureInfo.InvariantCulture));
        }

        if (options.MaxBudgetUsd is not null)
        {
            args.Add("--max-budget");
            args.Add(options.MaxBudgetUsd.Value.ToString(CultureInfo.InvariantCulture));
        }

        // MCP
        foreach (var path in options.McpConfigPaths)
        {
            args.Add("--mcp-config");
            args.Add(path);
        }

        if (options.StrictMcpConfig)
            args.Add("--strict-mcp-config");

        // Chrome
        if (options.ChromeEnabled == true)
            args.Add("--chrome");
        else if (options.ChromeEnabled == false)
            args.Add("--no-chrome");

        // Agents
        if (options.Agents is not null && options.Agents.Count > 0)
        {
            args.Add("--agents");
            args.Add(JsonSerializer.Serialize(options.Agents));
        }

        if (options.Agent is not null)
        {
            args.Add("--agent");
            args.Add(options.Agent);
        }

        // Verbose
        if (options.Verbose)
            args.Add("--verbose");

        // Working Directory
        if (options.WorkingDirectory is not null)
        {
            args.Add("--cwd");
            args.Add(options.WorkingDirectory);
        }

        foreach (var dir in options.AdditionalDirectories)
        {
            args.Add("--add-dir");
            args.Add(dir);
        }

        // Misc
        foreach (var dir in options.PluginDirectories)
        {
            args.Add("--plugin-dir");
            args.Add(dir);
        }

        if (options.DisableSlashCommands)
            args.Add("--disable-slash-commands");

        if (options.SettingsPath is not null)
        {
            args.Add("--settings-path");
            args.Add(options.SettingsPath);
        }

        if (options.SettingSources is not null)
        {
            foreach (var source in options.SettingSources)
            {
                args.Add("--settings-source");
                args.Add(source);
            }
        }

        // JSON Schema (structured output)
        if (jsonSchema is not null)
        {
            args.Add("--json-schema");
            args.Add(jsonSchema);
        }

        return args.ToArray();
    }

    public static string[] BuildInteractiveArguments(ClaudeCodeOptions options, string? sessionId = null)
    {
        var args = new List<string>();

        // No -p flag for interactive mode
        args.Add("--output-format");
        args.Add(OutputFormat.StreamJson.ToCliFlag());

        if (sessionId is not null)
        {
            args.Add("--session-id");
            args.Add(sessionId);
        }

        // Model
        if (options.Model is not null)
        {
            args.Add("--model");
            args.Add(options.Model);
        }

        // Permissions
        if (options.PermissionMode is not null)
        {
            args.Add("--permission-mode");
            args.Add(options.PermissionMode.Value.ToCliFlag());
        }

        if (options.DangerouslySkipPermissions)
            args.Add("--dangerously-skip-permissions");

        // System Prompt
        if (options.SystemPrompt is not null)
        {
            args.Add("--system-prompt");
            args.Add(options.SystemPrompt);
        }

        // Chrome
        if (options.ChromeEnabled == true)
            args.Add("--chrome");
        else if (options.ChromeEnabled == false)
            args.Add("--no-chrome");

        // Working Directory
        if (options.WorkingDirectory is not null)
        {
            args.Add("--cwd");
            args.Add(options.WorkingDirectory);
        }

        // MCP
        foreach (var path in options.McpConfigPaths)
        {
            args.Add("--mcp-config");
            args.Add(path);
        }

        // Verbose
        if (options.Verbose)
            args.Add("--verbose");

        return args.ToArray();
    }

    private static string CombinePrompts(string? first, string? second)
    {
        if (first is null) return second ?? "";
        if (second is null) return first;
        return $"{first}\n\n{second}";
    }
}
