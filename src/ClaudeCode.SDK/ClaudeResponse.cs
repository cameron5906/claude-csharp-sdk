using ClaudeCode.SDK.Process;

namespace ClaudeCode.SDK;

/// <summary>
/// Contains the full response from a Claude CLI invocation, including result text and metadata.
/// </summary>
public class ClaudeResponse
{
    internal ClaudeResponse(
        string result,
        string sessionId,
        decimal totalCostUsd,
        int durationMs,
        int durationApiMs,
        int numTurns,
        bool isError,
        ClaudeUsage? usage)
    {
        Result = result;
        SessionId = sessionId;
        TotalCostUsd = totalCostUsd;
        DurationMs = durationMs;
        DurationApiMs = durationApiMs;
        NumTurns = numTurns;
        IsError = isError;
        Usage = usage;
    }

    /// <summary>
    /// The text result from Claude.
    /// </summary>
    public string Result { get; }

    /// <summary>
    /// The session ID for this conversation.
    /// </summary>
    public string SessionId { get; }

    /// <summary>
    /// Total cost of this request in USD.
    /// </summary>
    public decimal TotalCostUsd { get; }

    /// <summary>
    /// Total duration of the request in milliseconds.
    /// </summary>
    public int DurationMs { get; }

    /// <summary>
    /// Duration of API calls only, in milliseconds.
    /// </summary>
    public int DurationApiMs { get; }

    /// <summary>
    /// Number of conversation turns in this request.
    /// </summary>
    public int NumTurns { get; }

    /// <summary>
    /// Whether the CLI reported an error.
    /// </summary>
    public bool IsError { get; }

    /// <summary>
    /// Token usage breakdown, if available.
    /// </summary>
    public ClaudeUsage? Usage { get; }

    internal static ClaudeResponse FromCliResponse(CliResponse r)
    {
        return new ClaudeResponse(
            result: r.Result ?? "",
            sessionId: r.SessionId,
            totalCostUsd: r.TotalCostUsd,
            durationMs: r.DurationMs,
            durationApiMs: r.DurationApiMs,
            numTurns: r.NumTurns,
            isError: r.IsError,
            usage: r.Usage is not null ? ClaudeUsage.FromCliUsage(r.Usage) : null);
    }

    internal static ClaudeResponse FromStreamEvent(CliStreamEvent evt, string resultText)
    {
        return new ClaudeResponse(
            result: resultText,
            sessionId: evt.SessionId ?? "",
            totalCostUsd: evt.TotalCostUsd,
            durationMs: evt.DurationMs,
            durationApiMs: evt.DurationApiMs,
            numTurns: evt.NumTurns,
            isError: evt.IsError,
            usage: evt.Usage is not null ? ClaudeUsage.FromCliUsage(evt.Usage) : null);
    }
}

/// <summary>
/// Contains the full response from a Claude CLI invocation, including a deserialized typed value.
/// </summary>
public sealed class ClaudeResponse<T> : ClaudeResponse
{
    internal ClaudeResponse(T value, ClaudeResponse inner)
        : base(
            inner.Result,
            inner.SessionId,
            inner.TotalCostUsd,
            inner.DurationMs,
            inner.DurationApiMs,
            inner.NumTurns,
            inner.IsError,
            inner.Usage)
    {
        Value = value;
    }

    /// <summary>
    /// The deserialized typed result.
    /// </summary>
    public T Value { get; }
}

/// <summary>
/// Token usage breakdown for a Claude request.
/// </summary>
public sealed class ClaudeUsage
{
    internal ClaudeUsage(long inputTokens, long outputTokens, long cacheReadTokens, long cacheCreationTokens, decimal costUsd)
    {
        InputTokens = inputTokens;
        OutputTokens = outputTokens;
        CacheReadTokens = cacheReadTokens;
        CacheCreationTokens = cacheCreationTokens;
        CostUsd = costUsd;
    }

    public long InputTokens { get; }
    public long OutputTokens { get; }
    public long CacheReadTokens { get; }
    public long CacheCreationTokens { get; }
    public decimal CostUsd { get; }

    internal static ClaudeUsage FromCliUsage(CliUsage u)
    {
        return new ClaudeUsage(u.InputTokens, u.OutputTokens, u.CacheReadTokens, u.CacheCreationTokens, u.CostUsd);
    }
}
