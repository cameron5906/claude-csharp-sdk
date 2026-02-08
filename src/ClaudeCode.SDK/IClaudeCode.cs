using ClaudeCode.SDK.Sessions;

namespace ClaudeCode.SDK;

public interface IClaudeCode
{
    ClaudeSessionBuilder Session();
    ClaudeSessionBuilder Session(ClaudeSessionData sessionData);

    // One-shot convenience (no persistent session)
    Task<string> AskAsync(string prompt, CancellationToken ct = default);
    Task<T> AskAsync<T>(string prompt, CancellationToken ct = default);

    // One-shot with full response metadata
    Task<ClaudeResponse> Response(string prompt, CancellationToken ct = default);
    Task<ClaudeResponse<T>> Response<T>(string prompt, CancellationToken ct = default);
}
