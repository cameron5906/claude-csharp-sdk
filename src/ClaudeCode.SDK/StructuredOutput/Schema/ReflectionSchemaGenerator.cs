using System.Collections;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClaudeCode.SDK.StructuredOutput.Schema;

public sealed class ReflectionSchemaGenerator : IJsonSchemaGenerator
{
    private readonly SchemaCache _cache;

    public ReflectionSchemaGenerator(SchemaCache cache)
    {
        _cache = cache;
    }

    public ReflectionSchemaGenerator() : this(new SchemaCache()) { }

    public string GenerateSchema<T>() => GenerateSchema(typeof(T));

    public string GenerateSchema(Type type)
    {
        return _cache.GetOrAdd(type, t =>
        {
            var schema = GenerateSchemaObject(t, new HashSet<Type>());
            return JsonSerializer.Serialize(schema, new JsonSerializerOptions { WriteIndented = false });
        });
    }

    private Dictionary<string, object> GenerateSchemaObject(Type type, HashSet<Type> visited)
    {
        // Handle nullable value types
        var underlyingNullable = Nullable.GetUnderlyingType(type);
        if (underlyingNullable is not null)
        {
            return new Dictionary<string, object>
            {
                ["anyOf"] = new object[]
                {
                    GenerateSchemaObject(underlyingNullable, visited),
                    new Dictionary<string, object> { ["type"] = "null" }
                }
            };
        }

        // Primitives
        if (type == typeof(string))
            return new Dictionary<string, object> { ["type"] = "string" };
        if (type == typeof(bool))
            return new Dictionary<string, object> { ["type"] = "boolean" };
        if (type == typeof(int) || type == typeof(long) || type == typeof(short) || type == typeof(byte))
            return new Dictionary<string, object> { ["type"] = "integer" };
        if (type == typeof(float) || type == typeof(double) || type == typeof(decimal))
            return new Dictionary<string, object> { ["type"] = "number" };
        if (type == typeof(DateTime) || type == typeof(DateTimeOffset))
            return new Dictionary<string, object> { ["type"] = "string", ["format"] = "date-time" };
        if (type == typeof(Guid))
            return new Dictionary<string, object> { ["type"] = "string", ["format"] = "uuid" };
        if (type == typeof(Uri))
            return new Dictionary<string, object> { ["type"] = "string", ["format"] = "uri" };
        if (type == typeof(JsonElement))
            return new Dictionary<string, object>(); // Any type

        // Enums
        if (type.IsEnum)
        {
            return new Dictionary<string, object>
            {
                ["type"] = "string",
                ["enum"] = Enum.GetNames(type).ToList<object>()
            };
        }

        // Arrays and lists
        if (type.IsArray)
        {
            return new Dictionary<string, object>
            {
                ["type"] = "array",
                ["items"] = GenerateSchemaObject(type.GetElementType()!, visited)
            };
        }

        if (type.IsGenericType)
        {
            var genericDef = type.GetGenericTypeDefinition();

            // List<T>, IList<T>, IEnumerable<T>, ICollection<T>, IReadOnlyList<T>
            if (genericDef == typeof(List<>) ||
                genericDef == typeof(IList<>) ||
                genericDef == typeof(IEnumerable<>) ||
                genericDef == typeof(ICollection<>) ||
                genericDef == typeof(IReadOnlyList<>) ||
                genericDef == typeof(IReadOnlyCollection<>))
            {
                return new Dictionary<string, object>
                {
                    ["type"] = "array",
                    ["items"] = GenerateSchemaObject(type.GetGenericArguments()[0], visited)
                };
            }

            // Dictionary<string, T>
            if (genericDef == typeof(Dictionary<,>) ||
                genericDef == typeof(IDictionary<,>) ||
                genericDef == typeof(IReadOnlyDictionary<,>))
            {
                var valueType = type.GetGenericArguments()[1];
                return new Dictionary<string, object>
                {
                    ["type"] = "object",
                    ["additionalProperties"] = GenerateSchemaObject(valueType, visited)
                };
            }
        }

        // IEnumerable (non-generic fallback)
        if (typeof(IEnumerable).IsAssignableFrom(type) && type != typeof(string))
        {
            return new Dictionary<string, object>
            {
                ["type"] = "array"
            };
        }

        // Complex objects - guard against circular references
        if (!visited.Add(type))
        {
            return new Dictionary<string, object> { ["type"] = "object" };
        }

        try
        {
            return GenerateObjectSchema(type, visited);
        }
        finally
        {
            visited.Remove(type);
        }
    }

    private Dictionary<string, object> GenerateObjectSchema(Type type, HashSet<Type> visited)
    {
        var schema = new Dictionary<string, object> { ["type"] = "object" };
        var properties = new Dictionary<string, object>();
        var required = new List<object>();

        // Check for record primary constructor parameters
        var ctorParams = GetPrimaryConstructorParameters(type);

        foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (prop.GetCustomAttribute<JsonIgnoreAttribute>() is not null)
                continue;

            var propName = prop.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name
                           ?? JsonNamingPolicy.CamelCase.ConvertName(prop.Name);

            var propSchema = GenerateSchemaObject(prop.PropertyType, visited);

            // Add description if available
            var description = prop.GetCustomAttribute<DescriptionAttribute>()?.Description;
            if (description is not null)
                propSchema["description"] = description;

            properties[propName] = propSchema;

            // Determine if required
            var isRequired = prop.GetCustomAttribute<RequiredAttribute>() is not null
                             || (ctorParams?.Contains(prop.Name, StringComparer.OrdinalIgnoreCase) == true);

            if (isRequired)
                required.Add(propName);
        }

        if (properties.Count > 0)
            schema["properties"] = properties;

        if (required.Count > 0)
            schema["required"] = required;

        return schema;
    }

    private static HashSet<string>? GetPrimaryConstructorParameters(Type type)
    {
        // For records and classes with primary constructors, find the constructor
        // whose parameters match property names
        var ctors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance);
        if (ctors.Length == 0) return null;

        // Use the constructor with the most parameters (primary constructor pattern)
        var primaryCtor = ctors.OrderByDescending(c => c.GetParameters().Length).First();
        var parameters = primaryCtor.GetParameters();

        if (parameters.Length == 0) return null;

        return new HashSet<string>(parameters.Select(p => p.Name!), StringComparer.OrdinalIgnoreCase);
    }
}
