using ClaudeCode.SDK.StructuredOutput;
using FluentAssertions;

namespace ClaudeCode.SDK.Tests.StructuredOutput;

public class StructuredOutputPromptInjectorTests
{
    [Fact]
    public void GeneratePromptSuffix_IncludesTypeNameAndSchema()
    {
        var schema = """{"type":"object","properties":{"name":{"type":"string"}}}""";
        var result = StructuredOutputPromptInjector.GeneratePromptSuffix(schema, typeof(TestType));

        result.Should().Contain("TestType");
        result.Should().Contain(schema);
        result.Should().Contain("JSON");
    }

    [Fact]
    public void GeneratePromptSuffix_IncludesInstructions()
    {
        var schema = """{"type":"string"}""";
        var result = StructuredOutputPromptInjector.GeneratePromptSuffix(schema, typeof(string));

        result.Should().Contain("MUST respond");
        result.Should().Contain("valid JSON");
    }

    private class TestType { }
}
