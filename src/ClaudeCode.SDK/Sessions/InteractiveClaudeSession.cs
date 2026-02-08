using System.Runtime.CompilerServices;
using System.Text;
using ClaudeCode.SDK.Exceptions;
using ClaudeCode.SDK.Files;
using ClaudeCode.SDK.Process;
using ClaudeCode.SDK.StructuredOutput;
using ClaudeCode.SDK.StructuredOutput.Parsing;
using ClaudeCode.SDK.Tools.Server;

namespace ClaudeCode.SDK.Sessions;

/// <summary>
/// Persistent process session using interactive mode.
/// Starts claude without -p, writes prompts to stdin, reads NDJSON from stdout.
/// </summary>
public sealed class InteractiveClaudeSession : IClaudeSession
{
    private readonly InteractiveCliExecutor _executor;
    private readonly ClaudeCodeOptions _options;
    private readonly StructuredOutputPipeline _structuredOutputPipeline;
    private readonly ClaudeSessionData _sessionData;

    private FileStagingDirectory? _stagingDirectory;
    private McpToolServer? _mcpToolServer;
    private bool _disposed;

    internal InteractiveClaudeSession(
        InteractiveCliExecutor executor,
        ClaudeCodeOptions options,
        StructuredOutputPipeline structuredOutputPipeline,
        ClaudeSessionData sessionData,
        FileStagingDirectory? stagingDirectory,
        McpToolServer? mcpToolServer)
    {
        _executor = executor;
        _options = options;
        _structuredOutputPipeline = structuredOutputPipeline;
        _sessionData = sessionData;
        _stagingDirectory = stagingDirectory;
        _mcpToolServer = mcpToolServer;
    }

    public string SessionId => _sessionData.SessionId;

    public ClaudeSessionData GetSessionData() => _sessionData;

    public async Task<string> AskAsync(string prompt, CancellationToken ct = default)
    {
        var (resultText, _) = await SendAndCollectAsync(prompt, ct);
        return resultText;
    }

    public async Task<T> AskAsync<T>(string prompt, CancellationToken ct = default)
    {
        var promptSuffix = _structuredOutputPipeline.GetPromptSuffix<T>();
        var fullPrompt = promptSuffix is not null ? $"{prompt}\n\n{promptSuffix}" : prompt;

        var result = await AskAsync(fullPrompt, ct);

        // Build a pseudo CliResponse for parsing
        var response = new CliResponse { Result = result };

        return _structuredOutputPipeline.ParseResponse<T>(response);
    }

    public async Task<ClaudeResponse> Response(string prompt, CancellationToken ct = default)
    {
        var (resultText, resultEvent) = await SendAndCollectAsync(prompt, ct);

        if (resultEvent is not null)
            return ClaudeResponse.FromStreamEvent(resultEvent, resultText);

        // Fallback if no result event was received
        return new ClaudeResponse(
            result: resultText,
            sessionId: _sessionData.SessionId,
            totalCostUsd: 0,
            durationMs: 0,
            durationApiMs: 0,
            numTurns: 0,
            isError: false,
            usage: null);
    }

    public async Task<ClaudeResponse<T>> Response<T>(string prompt, CancellationToken ct = default)
    {
        var promptSuffix = _structuredOutputPipeline.GetPromptSuffix<T>();
        var fullPrompt = promptSuffix is not null ? $"{prompt}\n\n{promptSuffix}" : prompt;

        var (resultText, resultEvent) = await SendAndCollectAsync(fullPrompt, ct);

        // Build a pseudo CliResponse for parsing
        var cliResponse = new CliResponse { Result = resultText };
        var value = _structuredOutputPipeline.ParseResponse<T>(cliResponse);

        ClaudeResponse claudeResponse;
        if (resultEvent is not null)
            claudeResponse = ClaudeResponse.FromStreamEvent(resultEvent, resultText);
        else
            claudeResponse = new ClaudeResponse(
                result: resultText,
                sessionId: _sessionData.SessionId,
                totalCostUsd: 0,
                durationMs: 0,
                durationApiMs: 0,
                numTurns: 0,
                isError: false,
                usage: null);

        return new ClaudeResponse<T>(value, claudeResponse);
    }

    public async IAsyncEnumerable<string> StreamAsync(
        string prompt,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        await foreach (var evt in _executor.SendAsync(prompt, ct))
        {
            if (evt.Type == "assistant" && evt.Subtype == "text_delta" && evt.Text is not null)
                yield return evt.Text;

            if (evt.Type == "result")
            {
                if (!string.IsNullOrEmpty(evt.SessionId))
                    _sessionData.SessionId = evt.SessionId;

                if (evt.IsError)
                    throw new ClaudeSessionException($"Claude returned error: {evt.Result}", _sessionData.SessionId);
            }
        }
    }

    public Task<string> StructuredResponse(string prompt, CancellationToken ct = default) => AskAsync(prompt, ct);
    public Task<T> StructuredResponse<T>(string prompt, CancellationToken ct = default) => AskAsync<T>(prompt, ct);

    /// <summary>
    /// Sends a prompt and collects the full result text and the result event (if any).
    /// </summary>
    private async Task<(string ResultText, CliStreamEvent? ResultEvent)> SendAndCollectAsync(
        string prompt, CancellationToken ct)
    {
        var resultBuilder = new StringBuilder();
        CliStreamEvent? resultEvent = null;

        await foreach (var evt in _executor.SendAsync(prompt, ct))
        {
            if (evt.Type == "assistant" && evt.Subtype == "text_delta" && evt.Text is not null)
                resultBuilder.Append(evt.Text);

            if (evt.Type == "result")
            {
                resultEvent = evt;

                if (!string.IsNullOrEmpty(evt.SessionId))
                    _sessionData.SessionId = evt.SessionId;

                if (evt.IsError)
                    throw new ClaudeSessionException($"Claude returned error: {evt.Result}", _sessionData.SessionId);

                return (evt.Result ?? resultBuilder.ToString(), resultEvent);
            }
        }

        return (resultBuilder.ToString(), resultEvent);
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        _disposed = true;

        await _executor.DisposeAsync();

        if (_mcpToolServer is not null)
            await _mcpToolServer.DisposeAsync();

        if (_stagingDirectory is not null)
            await _stagingDirectory.DisposeAsync();
    }
}
