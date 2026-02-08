using FluentAssertions;

namespace ClaudeCode.SDK.Tests;

public class ClaudeCodeOptionsTests
{
    [Fact]
    public void Clone_CreatesDeepCopy()
    {
        var original = new ClaudeCodeOptions
        {
            Model = "opus",
            AllowedTools = ["Read", "Write"],
            EnvironmentVariables = { ["KEY"] = "value" },
            MaxTurns = 10,
        };

        var clone = original.Clone();

        clone.Model.Should().Be("opus");
        clone.AllowedTools.Should().BeEquivalentTo(["Read", "Write"]);
        clone.EnvironmentVariables.Should().ContainKey("KEY");
        clone.MaxTurns.Should().Be(10);

        // Verify independence
        clone.AllowedTools.Add("Bash");
        original.AllowedTools.Should().HaveCount(2);

        clone.EnvironmentVariables["NEW"] = "val";
        original.EnvironmentVariables.Should().NotContainKey("NEW");
    }

    [Fact]
    public void Defaults_AreReasonable()
    {
        var options = new ClaudeCodeOptions();

        options.ClaudePath.Should().BeNull();
        options.Model.Should().BeNull();
        options.AllowedTools.Should().BeEmpty();
        options.DisallowedTools.Should().BeEmpty();
        options.EnvironmentVariables.Should().BeEmpty();
        options.DangerouslySkipPermissions.Should().BeFalse();
        options.ChromeEnabled.Should().BeNull();
        options.Verbose.Should().BeFalse();
        options.StructuredOutput.Should().NotBeNull();
        options.StructuredOutput.UseJsonSchemaFlag.Should().BeTrue();
        options.StructuredOutput.MaxRetries.Should().Be(1);
    }
}
