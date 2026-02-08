using System.Text.Json;
using ClaudeCode.SDK.Exceptions;
using ClaudeCode.SDK.Process;
using ClaudeCode.SDK.StructuredOutput.Parsing;
using FluentAssertions;

namespace ClaudeCode.SDK.Tests.StructuredOutput.Parsing;

public class StructuredOutputParserTests
{
    private record TestOutput(string Message, int Count);

    [Fact]
    public void Parse_StructuredOutputField_ParsesCorrectly()
    {
        var response = new CliResponse
        {
            Result = "some text",
            ExtensionData = new Dictionary<string, JsonElement>
            {
                ["structured_output"] = JsonSerializer.SerializeToElement(new { Message = "hello", Count = 5 })
            }
        };

        var result = StructuredOutputParser.Parse<TestOutput>(response);
        result.Message.Should().Be("hello");
        result.Count.Should().Be(5);
    }

    [Fact]
    public void Parse_ResultAsRawJson_ParsesCorrectly()
    {
        var response = new CliResponse
        {
            Result = """{"Message":"hello","Count":5}"""
        };

        var result = StructuredOutputParser.Parse<TestOutput>(response);
        result.Message.Should().Be("hello");
        result.Count.Should().Be(5);
    }

    [Fact]
    public void Parse_ResultInMarkdown_ParsesCorrectly()
    {
        var response = new CliResponse
        {
            Result = """
                Here is your result:

                ```json
                {"Message":"hello","Count":5}
                ```
                """
        };

        var result = StructuredOutputParser.Parse<TestOutput>(response);
        result.Message.Should().Be("hello");
        result.Count.Should().Be(5);
    }

    [Fact]
    public void Parse_ResultWithEmbeddedJson_ParsesCorrectly()
    {
        var response = new CliResponse
        {
            Result = """The result is: {"Message":"hello","Count":5}. That's all."""
        };

        var result = StructuredOutputParser.Parse<TestOutput>(response);
        result.Message.Should().Be("hello");
        result.Count.Should().Be(5);
    }

    [Fact]
    public void Parse_NullResult_ThrowsStructuredOutputException()
    {
        var response = new CliResponse { Result = null };

        var act = () => StructuredOutputParser.Parse<TestOutput>(response);
        act.Should().Throw<ClaudeStructuredOutputException>()
            .Which.TargetType.Should().Be(typeof(TestOutput));
    }

    [Fact]
    public void Parse_UnparseableResult_ThrowsStructuredOutputException()
    {
        var response = new CliResponse { Result = "Just regular text with no JSON" };

        var act = () => StructuredOutputParser.Parse<TestOutput>(response);
        act.Should().Throw<ClaudeStructuredOutputException>();
    }

    [Fact]
    public void Parse_CaseInsensitive_ParsesCorrectly()
    {
        var response = new CliResponse
        {
            Result = """{"message":"hello","count":5}"""
        };

        var result = StructuredOutputParser.Parse<TestOutput>(response);
        result.Message.Should().Be("hello");
        result.Count.Should().Be(5);
    }
}
