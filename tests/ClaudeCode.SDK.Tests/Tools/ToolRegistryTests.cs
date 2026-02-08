using ClaudeCode.SDK.Tools;
using FluentAssertions;

namespace ClaudeCode.SDK.Tests.Tools;

public class ToolRegistryTests
{
    [Fact]
    public void AddToolsFromType_FindsAttributedMethods()
    {
        var registry = new ToolRegistry();
        registry.AddToolsFromType<SampleTools>();

        var tools = registry.GetRegisteredTools();
        tools.Should().HaveCount(2);
    }

    [Fact]
    public void AddToolsFromType_CorrectName()
    {
        var registry = new ToolRegistry();
        registry.AddToolsFromType<SampleTools>();

        var tools = registry.GetRegisteredTools();
        tools.Should().Contain(t => t.Name == "get_weather");
        tools.Should().Contain(t => t.Name == "calculate_sum");
    }

    [Fact]
    public void AddToolsFromType_CorrectDescription()
    {
        var registry = new ToolRegistry();
        registry.AddToolsFromType<SampleTools>();

        var tool = registry.GetRegisteredTools().First(t => t.Name == "get_weather");
        tool.Description.Should().Be("Get the weather for a city");
    }

    [Fact]
    public void AddToolsFromType_CorrectParameters()
    {
        var registry = new ToolRegistry();
        registry.AddToolsFromType<SampleTools>();

        var tool = registry.GetRegisteredTools().First(t => t.Name == "get_weather");
        tool.Parameters.Should().HaveCount(1);
        tool.Parameters[0].Name.Should().Be("city");
        tool.Parameters[0].Type.Should().Be("string");
        tool.Parameters[0].Description.Should().Be("The city name");
    }

    [Fact]
    public void AddToolsFromType_CancellationTokenNotIncludedInParams()
    {
        var registry = new ToolRegistry();
        registry.AddToolsFromType<SampleTools>();

        var tool = registry.GetRegisteredTools().First(t => t.Name == "calculate_sum");
        tool.Parameters.Should().HaveCount(2);
        tool.Parameters.Should().NotContain(p => p.Name == "ct");
    }

    [Fact]
    public void AddTool_DelegateRegistration_Works()
    {
        var registry = new ToolRegistry();
        registry.AddTool("my_tool", "A test tool", (string input) => $"Result: {input}");

        var tools = registry.GetRegisteredTools();
        tools.Should().HaveCount(1);
        tools[0].Name.Should().Be("my_tool");
        tools[0].Parameters.Should().HaveCount(1);
    }

    [Fact]
    public void AddToolsFromType_DoesNotIncludeNonAttributedMethods()
    {
        var registry = new ToolRegistry();
        registry.AddToolsFromType<SampleTools>();

        var tools = registry.GetRegisteredTools();
        tools.Should().NotContain(t => t.Name == "NotATool");
    }

    [Fact]
    public void AddToolsFromType_WithOptionalParameter_MarksNotRequired()
    {
        var registry = new ToolRegistry();
        registry.AddToolsFromType<ToolWithOptionalParam>();

        var tool = registry.GetRegisteredTools().First();
        var optionalParam = tool.Parameters.First(p => p.Name == "format");
        optionalParam.Required.Should().BeFalse();
    }

    // Test tool classes
    public class SampleTools
    {
        [ClaudeTool("get_weather", "Get the weather for a city")]
        public string GetWeather([ClaudeToolParameter("The city name")] string city)
        {
            return $"Sunny in {city}";
        }

        [ClaudeTool("calculate_sum", "Sum two numbers")]
        public Task<int> CalculateSum(int a, int b, CancellationToken ct)
        {
            return Task.FromResult(a + b);
        }

        public string NotATool() => "not a tool";
    }

    public class ToolWithOptionalParam
    {
        [ClaudeTool("format_data", "Format data")]
        public string FormatData(string data, string format = "json")
        {
            return data;
        }
    }
}
