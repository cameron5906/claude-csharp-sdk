using System.Runtime.CompilerServices;
using ClaudeCode.SDK.Configuration;
using ClaudeCode.SDK.Exceptions;
using ClaudeCode.SDK.Files;
using ClaudeCode.SDK.Process;
using ClaudeCode.SDK.StructuredOutput;
using ClaudeCode.SDK.StructuredOutput.Schema;
using ClaudeCode.SDK.Tools;
using ClaudeCode.SDK.Tools.Server;

namespace ClaudeCode.SDK.Sessions;

/// <summary>
/// Default session using one-shot -p mode.
/// Each call builds args, executes via ICliExecutor, and parses the response.
/// Uses --session-id for conversation continuity.
/// </summary>
public sealed class ClaudeSession : IClaudeSession
{
    private readonly ICliExecutor _executor;
    private readonly ClaudeCodeOptions _options;
    private readonly StructuredOutputPipeline _structuredOutputPipeline;
    private readonly ClaudeSessionData _sessionData;

    private FileStagingDirectory? _stagingDirectory;
    private McpToolServer? _mcpToolServer;
    private bool _disposed;

    internal ClaudeSession(
        ICliExecutor executor,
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
        var response = await ExecuteAsync(prompt, ct);
        return response.Result ?? "";
    }

    public async Task<T> AskAsync<T>(string prompt, CancellationToken ct = default)
    {
        return await _structuredOutputPipeline.ExecuteWithRetriesAsync<T>(
            async (jsonSchema, promptSuffix) =>
            {
                var args = CommandLineBuilder.BuildArguments(
                    _options, prompt, OutputFormat.Json, _sessionData.SessionId,
                    jsonSchema: jsonSchema,
                    appendSystemPrompt: promptSuffix);

                var response = await _executor.ExecuteAsync(args, null, GetEnvironment(), ct);

                if (!string.IsNullOrEmpty(response.SessionId))
                    _sessionData.SessionId = response.SessionId;

                if (response.IsError)
                    throw new ClaudeSessionException($"Claude returned error: {response.Result}", _sessionData.SessionId);

                return response;
            },
            ct);
    }

    public async Task<ClaudeResponse> Response(string prompt, CancellationToken ct = default)
    {
        var response = await ExecuteAsync(prompt, ct);
        return ClaudeResponse.FromCliResponse(response);
    }

    public async Task<ClaudeResponse<T>> Response<T>(string prompt, CancellationToken ct = default)
    {
        var (value, cliResponse) = await _structuredOutputPipeline.ExecuteWithRetriesAndResponseAsync<T>(
            async (jsonSchema, promptSuffix) =>
            {
                var args = CommandLineBuilder.BuildArguments(
                    _options, prompt, OutputFormat.Json, _sessionData.SessionId,
                    jsonSchema: jsonSchema,
                    appendSystemPrompt: promptSuffix);

                var response = await _executor.ExecuteAsync(args, null, GetEnvironment(), ct);

                if (!string.IsNullOrEmpty(response.SessionId))
                    _sessionData.SessionId = response.SessionId;

                if (response.IsError)
                    throw new ClaudeSessionException($"Claude returned error: {response.Result}", _sessionData.SessionId);

                return response;
            },
            ct);

        var claudeResponse = ClaudeResponse.FromCliResponse(cliResponse);
        return new ClaudeResponse<T>(value, claudeResponse);
    }

    public async IAsyncEnumerable<string> StreamAsync(
        string prompt,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        var streamOptions = _options.Clone();
        streamOptions.Verbose = true; // Required for stream-json

        var args = CommandLineBuilder.BuildArguments(
            streamOptions, prompt, OutputFormat.StreamJson, _sessionData.SessionId);

        await foreach (var evt in _executor.StreamAsync(args, null, GetEnvironment(), ct))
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

    private async Task<CliResponse> ExecuteAsync(string prompt, CancellationToken ct)
    {
        var args = CommandLineBuilder.BuildArguments(_options, prompt, OutputFormat.Json, _sessionData.SessionId);
        var response = await _executor.ExecuteAsync(args, null, GetEnvironment(), ct);

        if (!string.IsNullOrEmpty(response.SessionId))
            _sessionData.SessionId = response.SessionId;

        if (response.IsError)
            throw new ClaudeSessionException($"Claude returned error: {response.Result}", _sessionData.SessionId);

        return response;
    }

    private IDictionary<string, string>? GetEnvironment()
    {
        return _options.EnvironmentVariables.Count > 0 ? _options.EnvironmentVariables : null;
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        _disposed = true;

        if (_mcpToolServer is not null)
            await _mcpToolServer.DisposeAsync();

        if (_stagingDirectory is not null)
            await _stagingDirectory.DisposeAsync();
    }
}
