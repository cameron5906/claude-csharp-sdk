using ClaudeCode.SDK.Configuration;
using FluentAssertions;

namespace ClaudeCode.SDK.Tests.Configuration;

public class ModelAliasTests
{
    [Theory]
    [InlineData(ModelAlias.Sonnet, "sonnet")]
    [InlineData(ModelAlias.Opus, "opus")]
    [InlineData(ModelAlias.Haiku, "haiku")]
    public void ToModelString_ReturnsCorrectValue(ModelAlias alias, string expected)
    {
        alias.ToModelString().Should().Be(expected);
    }
}
