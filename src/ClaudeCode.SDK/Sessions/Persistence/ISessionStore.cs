namespace ClaudeCode.SDK.Sessions.Persistence;

public interface ISessionStore
{
    Task SaveAsync(string key, ClaudeSessionData data, CancellationToken ct);
    Task<ClaudeSessionData?> LoadAsync(string key, CancellationToken ct);
    Task DeleteAsync(string key, CancellationToken ct);
}
