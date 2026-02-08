using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using ClaudeCode.SDK.StructuredOutput.Schema;
using FluentAssertions;

namespace ClaudeCode.SDK.Tests.StructuredOutput.Schema;

public class ReflectionSchemaGeneratorTests
{
    private readonly ReflectionSchemaGenerator _generator = new();

    [Fact]
    public void GenerateSchema_String_ReturnsStringType()
    {
        var schema = JsonDocument.Parse(_generator.GenerateSchema<string>());
        schema.RootElement.GetProperty("type").GetString().Should().Be("string");
    }

    [Fact]
    public void GenerateSchema_Int_ReturnsIntegerType()
    {
        var schema = JsonDocument.Parse(_generator.GenerateSchema<int>());
        schema.RootElement.GetProperty("type").GetString().Should().Be("integer");
    }

    [Fact]
    public void GenerateSchema_Double_ReturnsNumberType()
    {
        var schema = JsonDocument.Parse(_generator.GenerateSchema<double>());
        schema.RootElement.GetProperty("type").GetString().Should().Be("number");
    }

    [Fact]
    public void GenerateSchema_Bool_ReturnsBooleanType()
    {
        var schema = JsonDocument.Parse(_generator.GenerateSchema<bool>());
        schema.RootElement.GetProperty("type").GetString().Should().Be("boolean");
    }

    [Fact]
    public void GenerateSchema_DateTime_ReturnsDateTimeFormat()
    {
        var schema = JsonDocument.Parse(_generator.GenerateSchema<DateTime>());
        schema.RootElement.GetProperty("type").GetString().Should().Be("string");
        schema.RootElement.GetProperty("format").GetString().Should().Be("date-time");
    }

    [Fact]
    public void GenerateSchema_Enum_ReturnsEnumValues()
    {
        var schema = JsonDocument.Parse(_generator.GenerateSchema<DayOfWeek>());
        schema.RootElement.GetProperty("type").GetString().Should().Be("string");
        var enumValues = schema.RootElement.GetProperty("enum");
        enumValues.GetArrayLength().Should().Be(7);
        enumValues[0].GetString().Should().Be("Sunday");
    }

    [Fact]
    public void GenerateSchema_Array_ReturnsArrayWithItems()
    {
        var schema = JsonDocument.Parse(_generator.GenerateSchema<string[]>());
        schema.RootElement.GetProperty("type").GetString().Should().Be("array");
        schema.RootElement.GetProperty("items").GetProperty("type").GetString().Should().Be("string");
    }

    [Fact]
    public void GenerateSchema_List_ReturnsArrayWithItems()
    {
        var schema = JsonDocument.Parse(_generator.GenerateSchema<List<int>>());
        schema.RootElement.GetProperty("type").GetString().Should().Be("array");
        schema.RootElement.GetProperty("items").GetProperty("type").GetString().Should().Be("integer");
    }

    [Fact]
    public void GenerateSchema_Dictionary_ReturnsObjectWithAdditionalProperties()
    {
        var schema = JsonDocument.Parse(_generator.GenerateSchema<Dictionary<string, int>>());
        schema.RootElement.GetProperty("type").GetString().Should().Be("object");
        schema.RootElement.GetProperty("additionalProperties").GetProperty("type").GetString().Should().Be("integer");
    }

    [Fact]
    public void GenerateSchema_NullableInt_ReturnsAnyOf()
    {
        var schema = JsonDocument.Parse(_generator.GenerateSchema<int?>());
        schema.RootElement.GetProperty("anyOf").GetArrayLength().Should().Be(2);
    }

    [Fact]
    public void GenerateSchema_SimpleObject_ReturnsObjectSchema()
    {
        var schema = JsonDocument.Parse(_generator.GenerateSchema<SimpleObject>());
        schema.RootElement.GetProperty("type").GetString().Should().Be("object");

        var properties = schema.RootElement.GetProperty("properties");
        properties.GetProperty("name").GetProperty("type").GetString().Should().Be("string");
        properties.GetProperty("age").GetProperty("type").GetString().Should().Be("integer");
    }

    [Fact]
    public void GenerateSchema_Record_HasRequiredFromCtorParams()
    {
        var schema = JsonDocument.Parse(_generator.GenerateSchema<SimpleRecord>());
        schema.RootElement.GetProperty("type").GetString().Should().Be("object");

        var required = schema.RootElement.GetProperty("required");
        var requiredValues = Enumerable.Range(0, required.GetArrayLength())
            .Select(i => required[i].GetString())
            .ToList();

        requiredValues.Should().Contain("message");
        requiredValues.Should().Contain("wordCount");
    }

    [Fact]
    public void GenerateSchema_WithJsonPropertyName_UsesCustomName()
    {
        var schema = JsonDocument.Parse(_generator.GenerateSchema<ObjectWithJsonPropertyName>());
        var properties = schema.RootElement.GetProperty("properties");
        properties.TryGetProperty("custom_name", out _).Should().BeTrue();
    }

    [Fact]
    public void GenerateSchema_WithDescription_IncludesDescription()
    {
        var schema = JsonDocument.Parse(_generator.GenerateSchema<ObjectWithDescription>());
        var properties = schema.RootElement.GetProperty("properties");
        properties.GetProperty("name").GetProperty("description").GetString()
            .Should().Be("The person's name");
    }

    [Fact]
    public void GenerateSchema_WithRequired_MarksRequired()
    {
        var schema = JsonDocument.Parse(_generator.GenerateSchema<ObjectWithRequired>());
        var required = schema.RootElement.GetProperty("required");
        var requiredValues = Enumerable.Range(0, required.GetArrayLength())
            .Select(i => required[i].GetString())
            .ToList();

        requiredValues.Should().Contain("name");
    }

    [Fact]
    public void GenerateSchema_NestedObject_GeneratesRecursively()
    {
        var schema = JsonDocument.Parse(_generator.GenerateSchema<NestedObject>());
        var properties = schema.RootElement.GetProperty("properties");
        var childProp = properties.GetProperty("child");
        childProp.GetProperty("type").GetString().Should().Be("object");
        childProp.GetProperty("properties").GetProperty("name").GetProperty("type").GetString().Should().Be("string");
    }

    [Fact]
    public void GenerateSchema_Guid_ReturnsUuidFormat()
    {
        var schema = JsonDocument.Parse(_generator.GenerateSchema<Guid>());
        schema.RootElement.GetProperty("type").GetString().Should().Be("string");
        schema.RootElement.GetProperty("format").GetString().Should().Be("uuid");
    }

    [Fact]
    public void GenerateSchema_Caches_ReturnsSameResult()
    {
        var schema1 = _generator.GenerateSchema<SimpleObject>();
        var schema2 = _generator.GenerateSchema<SimpleObject>();

        schema1.Should().BeSameAs(schema2); // Same reference from cache
    }

    [Fact]
    public void GenerateSchema_CircularReference_DoesNotStackOverflow()
    {
        // Should not throw StackOverflowException
        var schema = _generator.GenerateSchema<CircularObject>();
        schema.Should().NotBeNullOrEmpty();
    }

    // Test types
    private class SimpleObject
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }
    }

    private record SimpleRecord(string Message, int WordCount);

    private class ObjectWithJsonPropertyName
    {
        [JsonPropertyName("custom_name")]
        public string Name { get; set; } = "";
    }

    private class ObjectWithDescription
    {
        [Description("The person's name")]
        public string Name { get; set; } = "";
    }

    private class ObjectWithRequired
    {
        [Required]
        public string Name { get; set; } = "";
        public string? Optional { get; set; }
    }

    private class NestedObject
    {
        public SimpleObject Child { get; set; } = new();
    }

    private class CircularObject
    {
        public string Name { get; set; } = "";
        public CircularObject? Self { get; set; }
    }
}
