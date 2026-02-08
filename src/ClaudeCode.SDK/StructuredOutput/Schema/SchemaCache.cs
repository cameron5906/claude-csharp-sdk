using System.Collections.Concurrent;

namespace ClaudeCode.SDK.StructuredOutput.Schema;

public sealed class SchemaCache
{
    private readonly ConcurrentDictionary<Type, string> _cache = new();

    public string GetOrAdd(Type type, Func<Type, string> factory)
    {
        return _cache.GetOrAdd(type, factory);
    }

    public void Clear() => _cache.Clear();
}
