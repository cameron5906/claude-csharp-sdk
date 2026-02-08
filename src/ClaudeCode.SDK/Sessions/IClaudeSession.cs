namespace ClaudeCode.SDK.Sessions;

public interface IClaudeSession : IAsyncDisposable
{
    string SessionId { get; }
    ClaudeSessionData GetSessionData();

    // One-shot queries
    Task<string> AskAsync(string prompt, CancellationToken ct = default);
    Task<T> AskAsync<T>(string prompt, CancellationToken ct = default);

    // Full response with metadata
    Task<ClaudeResponse> Response(string prompt, CancellationToken ct = default);
    Task<ClaudeResponse<T>> Response<T>(string prompt, CancellationToken ct = default);

    // Streaming
    IAsyncEnumerable<string> StreamAsync(string prompt, CancellationToken ct = default);

    // Aliases (renamed from Question/Question<T>)
    Task<string> StructuredResponse(string prompt, CancellationToken ct = default);
    Task<T> StructuredResponse<T>(string prompt, CancellationToken ct = default);
}
