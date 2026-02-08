namespace ClaudeCode.SDK.StructuredOutput.Schema;

public interface IJsonSchemaGenerator
{
    string GenerateSchema(Type type);
    string GenerateSchema<T>();
}
