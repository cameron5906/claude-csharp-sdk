using System.Collections.Concurrent;

namespace ClaudeCode.SDK.Sessions.Persistence;

public sealed class InMemorySessionStore : ISessionStore
{
    private readonly ConcurrentDictionary<string, ClaudeSessionData> _store = new();

    public Task SaveAsync(string key, ClaudeSessionData data, CancellationToken ct)
    {
        _store[key] = data;
        return Task.CompletedTask;
    }

    public Task<ClaudeSessionData?> LoadAsync(string key, CancellationToken ct)
    {
        _store.TryGetValue(key, out var data);
        return Task.FromResult(data);
    }

    public Task DeleteAsync(string key, CancellationToken ct)
    {
        _store.TryRemove(key, out _);
        return Task.CompletedTask;
    }
}
