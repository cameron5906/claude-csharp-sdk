using ClaudeCode.SDK.Process;
using FluentAssertions;
using PermissionMode = ClaudeCode.SDK.Configuration.PermissionMode;
using OutputFormat = ClaudeCode.SDK.Configuration.OutputFormat;

namespace ClaudeCode.SDK.Tests.Process;

public class CommandLineBuilderTests
{
    [Fact]
    public void BuildArguments_MinimalOptions_IncludesPromptAndOutputFormat()
    {
        var options = new ClaudeCodeOptions();
        var args = CommandLineBuilder.BuildArguments(options, "hello");

        args.Should().Contain("-p");
        args.Should().Contain("hello");
        args.Should().Contain("--output-format");
        args.Should().Contain("json");
    }

    [Fact]
    public void BuildArguments_WithModel_AddsModelFlag()
    {
        var options = new ClaudeCodeOptions { Model = "opus" };
        var args = CommandLineBuilder.BuildArguments(options, "hello");

        args.Should().ContainInConsecutiveOrder("--model", "opus");
    }

    [Fact]
    public void BuildArguments_WithSessionId_AddsSessionIdFlag()
    {
        var options = new ClaudeCodeOptions();
        var args = CommandLineBuilder.BuildArguments(options, "hello", sessionId: "abc123");

        args.Should().ContainInConsecutiveOrder("--session-id", "abc123");
    }

    [Fact]
    public void BuildArguments_WithMaxTurns_AddsMaxTurnsFlag()
    {
        var options = new ClaudeCodeOptions { MaxTurns = 5 };
        var args = CommandLineBuilder.BuildArguments(options, "hello");

        args.Should().ContainInConsecutiveOrder("--max-turns", "5");
    }

    [Fact]
    public void BuildArguments_WithMaxBudget_AddsMaxBudgetFlag()
    {
        var options = new ClaudeCodeOptions { MaxBudgetUsd = 5.50m };
        var args = CommandLineBuilder.BuildArguments(options, "hello");

        args.Should().ContainInConsecutiveOrder("--max-budget", "5.50");
    }

    [Fact]
    public void BuildArguments_WithChromeEnabled_AddsChromeFlag()
    {
        var options = new ClaudeCodeOptions { ChromeEnabled = true };
        var args = CommandLineBuilder.BuildArguments(options, "hello");

        args.Should().Contain("--chrome");
        args.Should().NotContain("--no-chrome");
    }

    [Fact]
    public void BuildArguments_WithChromeDisabled_AddsNoChromeFlag()
    {
        var options = new ClaudeCodeOptions { ChromeEnabled = false };
        var args = CommandLineBuilder.BuildArguments(options, "hello");

        args.Should().Contain("--no-chrome");
        args.Should().NotContain("--chrome");
    }

    [Fact]
    public void BuildArguments_WithChromeNull_NoChromeFlagAdded()
    {
        var options = new ClaudeCodeOptions { ChromeEnabled = null };
        var args = CommandLineBuilder.BuildArguments(options, "hello");

        args.Should().NotContain("--chrome");
        args.Should().NotContain("--no-chrome");
    }

    [Fact]
    public void BuildArguments_WithAllowedTools_AddsAllowedToolsFlags()
    {
        var options = new ClaudeCodeOptions { AllowedTools = ["Read", "Bash(npm *)"] };
        var args = CommandLineBuilder.BuildArguments(options, "hello");

        args.Should().ContainInConsecutiveOrder("--allowedTools", "Read");
        args.Should().Contain("Bash(npm *)");
    }

    [Fact]
    public void BuildArguments_WithPermissionMode_AddsPermissionModeFlag()
    {
        var options = new ClaudeCodeOptions { PermissionMode = PermissionMode.AcceptEdits };
        var args = CommandLineBuilder.BuildArguments(options, "hello");

        args.Should().ContainInConsecutiveOrder("--permission-mode", "accept-edits");
    }

    [Fact]
    public void BuildArguments_WithSystemPrompt_AddsSystemPromptFlag()
    {
        var options = new ClaudeCodeOptions { SystemPrompt = "You are a helpful assistant" };
        var args = CommandLineBuilder.BuildArguments(options, "hello");

        args.Should().ContainInConsecutiveOrder("--system-prompt", "You are a helpful assistant");
    }

    [Fact]
    public void BuildArguments_WithWorkingDirectory_AddsCwdFlag()
    {
        var options = new ClaudeCodeOptions { WorkingDirectory = "/tmp/test" };
        var args = CommandLineBuilder.BuildArguments(options, "hello");

        args.Should().ContainInConsecutiveOrder("--cwd", "/tmp/test");
    }

    [Fact]
    public void BuildArguments_WithVerbose_AddsVerboseFlag()
    {
        var options = new ClaudeCodeOptions { Verbose = true };
        var args = CommandLineBuilder.BuildArguments(options, "hello");

        args.Should().Contain("--verbose");
    }

    [Fact]
    public void BuildArguments_WithJsonSchema_AddsJsonSchemaFlag()
    {
        var options = new ClaudeCodeOptions();
        var schema = """{"type":"object","properties":{"name":{"type":"string"}}}""";
        var args = CommandLineBuilder.BuildArguments(options, "hello", jsonSchema: schema);

        args.Should().ContainInConsecutiveOrder("--json-schema", schema);
    }

    [Fact]
    public void BuildArguments_WithStreamJson_SetsStreamJsonFormat()
    {
        var options = new ClaudeCodeOptions();
        var args = CommandLineBuilder.BuildArguments(options, "hello", OutputFormat.StreamJson);

        args.Should().ContainInConsecutiveOrder("--output-format", "stream-json");
    }

    [Fact]
    public void BuildArguments_WithMcpConfig_AddsMcpConfigFlags()
    {
        var options = new ClaudeCodeOptions { McpConfigPaths = ["/path/to/config.json"] };
        var args = CommandLineBuilder.BuildArguments(options, "hello");

        args.Should().ContainInConsecutiveOrder("--mcp-config", "/path/to/config.json");
    }

    [Fact]
    public void BuildArguments_WithNoSessionPersistence_AddsFlag()
    {
        var options = new ClaudeCodeOptions { NoSessionPersistence = true };
        var args = CommandLineBuilder.BuildArguments(options, "hello");

        args.Should().Contain("--no-session-persistence");
    }

    [Fact]
    public void BuildArguments_WithDangerouslySkipPermissions_AddsFlag()
    {
        var options = new ClaudeCodeOptions { DangerouslySkipPermissions = true };
        var args = CommandLineBuilder.BuildArguments(options, "hello");

        args.Should().Contain("--dangerously-skip-permissions");
    }

    [Fact]
    public void BuildArguments_WithAdditionalDirectories_AddsAddDirFlags()
    {
        var options = new ClaudeCodeOptions { AdditionalDirectories = ["/dir1", "/dir2"] };
        var args = CommandLineBuilder.BuildArguments(options, "hello");

        args.Should().ContainInConsecutiveOrder("--add-dir", "/dir1");
        args.Should().ContainInConsecutiveOrder("--add-dir", "/dir2");
    }

    [Fact]
    public void BuildArguments_WithFallbackModel_AddsFallbackModelFlag()
    {
        var options = new ClaudeCodeOptions { FallbackModel = "haiku" };
        var args = CommandLineBuilder.BuildArguments(options, "hello");

        args.Should().ContainInConsecutiveOrder("--fallback-model", "haiku");
    }

    [Fact]
    public void BuildArguments_WithAppendSystemPrompt_CombinesPrompts()
    {
        var options = new ClaudeCodeOptions { AppendSystemPrompt = "base" };
        var args = CommandLineBuilder.BuildArguments(options, "hello", appendSystemPrompt: "extra");

        args.Should().Contain("--append-system-prompt");
        var idx = Array.IndexOf(args, "--append-system-prompt");
        args[idx + 1].Should().Contain("base").And.Contain("extra");
    }

    [Fact]
    public void BuildInteractiveArguments_NoPromptFlag()
    {
        var options = new ClaudeCodeOptions { Model = "opus" };
        var args = CommandLineBuilder.BuildInteractiveArguments(options);

        args.Should().NotContain("-p");
        args.Should().ContainInConsecutiveOrder("--output-format", "stream-json");
        args.Should().ContainInConsecutiveOrder("--model", "opus");
    }
}
