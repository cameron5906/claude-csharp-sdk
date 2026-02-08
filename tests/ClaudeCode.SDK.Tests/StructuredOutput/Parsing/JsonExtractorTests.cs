using ClaudeCode.SDK.StructuredOutput.Parsing;
using FluentAssertions;

namespace ClaudeCode.SDK.Tests.StructuredOutput.Parsing;

public class JsonExtractorTests
{
    [Fact]
    public void TryExtractJson_RawJson_ReturnsAsIs()
    {
        var json = """{"name":"test","value":42}""";
        JsonExtractor.TryExtractJson(json).Should().Be(json);
    }

    [Fact]
    public void TryExtractJson_RawJsonArray_ReturnsAsIs()
    {
        var json = """[1,2,3]""";
        JsonExtractor.TryExtractJson(json).Should().Be(json);
    }

    [Fact]
    public void TryExtractJson_JsonCodeBlock_ExtractsContent()
    {
        var text = """
            Here is the result:

            ```json
            {"name":"test","value":42}
            ```

            Hope that helps!
            """;

        var result = JsonExtractor.TryExtractJson(text);
        result.Should().Be("""{"name":"test","value":42}""");
    }

    [Fact]
    public void TryExtractJson_GenericCodeBlock_ExtractsJson()
    {
        var text = """
            Here is the result:

            ```
            {"name":"test","value":42}
            ```
            """;

        var result = JsonExtractor.TryExtractJson(text);
        result.Should().Be("""{"name":"test","value":42}""");
    }

    [Fact]
    public void TryExtractJson_EmbeddedJson_FindsBalancedBraces()
    {
        var text = """Sure! Here is the result: {"name":"test","value":42} Let me know if you need anything else.""";

        var result = JsonExtractor.TryExtractJson(text);
        result.Should().Be("""{"name":"test","value":42}""");
    }

    [Fact]
    public void TryExtractJson_EmbeddedArray_FindsBalancedBrackets()
    {
        var text = """The data is: [1, 2, 3] and that's it.""";

        var result = JsonExtractor.TryExtractJson(text);
        result.Should().Be("[1, 2, 3]");
    }

    [Fact]
    public void TryExtractJson_NestedJson_FindsCorrectBalance()
    {
        var text = """Result: {"outer":{"inner":"value"},"array":[1,2]} done""";

        var result = JsonExtractor.TryExtractJson(text);
        result.Should().Be("""{"outer":{"inner":"value"},"array":[1,2]}""");
    }

    [Fact]
    public void TryExtractJson_StringsWithBraces_RespectsStringLiterals()
    {
        var json = """{"message":"Hello {world}","count":1}""";
        var text = $"Here: {json} end";

        var result = JsonExtractor.TryExtractJson(text);
        result.Should().Be(json);
    }

    [Fact]
    public void TryExtractJson_EmptyInput_ReturnsNull()
    {
        JsonExtractor.TryExtractJson("").Should().BeNull();
        JsonExtractor.TryExtractJson("  ").Should().BeNull();
    }

    [Fact]
    public void TryExtractJson_NullInput_ReturnsNull()
    {
        JsonExtractor.TryExtractJson(null!).Should().BeNull();
    }

    [Fact]
    public void TryExtractJson_NoJson_ReturnsNull()
    {
        JsonExtractor.TryExtractJson("Just some regular text without JSON").Should().BeNull();
    }

    [Fact]
    public void TryExtractJson_WhitespaceAround_TrimsResult()
    {
        var text = """

            {"name":"test"}

            """;

        var result = JsonExtractor.TryExtractJson(text);
        result.Should().Be("""{"name":"test"}""");
    }

    [Fact]
    public void TryExtractJson_EscapedQuotesInString_HandlesCorrectly()
    {
        var json = """{"message":"He said \"hello\"","count":1}""";
        var result = JsonExtractor.TryExtractJson(json);
        result.Should().Be(json);
    }

    [Fact]
    public void FindBalancedJson_UnbalancedBraces_ReturnsNull()
    {
        JsonExtractor.FindBalancedJson("{incomplete").Should().BeNull();
    }
}
