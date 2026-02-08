using ClaudeCode.SDK.Configuration;
using FluentAssertions;

namespace ClaudeCode.SDK.Tests.Configuration;

public class PermissionModeTests
{
    [Theory]
    [InlineData(PermissionMode.Default, "default")]
    [InlineData(PermissionMode.AcceptEdits, "accept-edits")]
    [InlineData(PermissionMode.Plan, "plan")]
    [InlineData(PermissionMode.Delegate, "delegate")]
    [InlineData(PermissionMode.DontAsk, "dont-ask")]
    [InlineData(PermissionMode.BypassPermissions, "bypass-permissions")]
    public void ToCliFlag_ReturnsCorrectValue(PermissionMode mode, string expected)
    {
        mode.ToCliFlag().Should().Be(expected);
    }
}
