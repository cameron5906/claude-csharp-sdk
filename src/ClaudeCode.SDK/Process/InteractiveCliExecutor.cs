using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using ClaudeCode.SDK.Exceptions;

namespace ClaudeCode.SDK.Process;

/// <summary>
/// Manages a persistent claude process for interactive multi-turn sessions.
/// Writes prompts to stdin and reads NDJSON responses from stdout.
/// </summary>
public sealed class InteractiveCliExecutor : IAsyncDisposable
{
    private readonly string _claudePath;
    private readonly string[] _baseArgs;
    private readonly IDictionary<string, string>? _environmentVariables;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    private System.Diagnostics.Process? _process;
    private bool _disposed;

    public InteractiveCliExecutor(
        string claudePath,
        string[] baseArgs,
        IDictionary<string, string>? environmentVariables = null)
    {
        _claudePath = claudePath;
        _baseArgs = baseArgs;
        _environmentVariables = environmentVariables;
    }

    public bool IsRunning => _process is { HasExited: false };

    public async Task EnsureStartedAsync(CancellationToken ct)
    {
        if (IsRunning) return;

        await _semaphore.WaitAsync(ct);
        try
        {
            if (IsRunning) return;

            _process?.Dispose();
            _process = StartProcess();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async IAsyncEnumerable<CliStreamEvent> SendAsync(
        string prompt,
        [EnumeratorCancellation] CancellationToken ct)
    {
        await EnsureStartedAsync(ct);
        await _semaphore.WaitAsync(ct);

        try
        {
            var process = _process ?? throw new ClaudeSessionException("Interactive process is not running", null);

            // Write the prompt followed by a newline
            await process.StandardInput.WriteLineAsync(prompt.AsMemory(), ct);
            await process.StandardInput.FlushAsync();

            // Read NDJSON events until we get a result event
            while (!ct.IsCancellationRequested)
            {
                var line = await process.StandardOutput.ReadLineAsync(ct);
                if (line is null)
                {
                    throw new ClaudeSessionException("Interactive process stream ended unexpectedly", null);
                }

                if (string.IsNullOrWhiteSpace(line))
                    continue;

                CliStreamEvent? evt;
                try
                {
                    evt = JsonSerializer.Deserialize<CliStreamEvent>(line);
                }
                catch (JsonException)
                {
                    continue;
                }

                if (evt is null) continue;

                yield return evt;

                // Result event signals end of this turn
                if (evt.Type == "result")
                    yield break;
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private System.Diagnostics.Process StartProcess()
    {
        var psi = new ProcessStartInfo
        {
            FileName = _claudePath,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        foreach (var arg in _baseArgs)
            psi.ArgumentList.Add(arg);

        if (_environmentVariables is not null)
        {
            foreach (var (key, value) in _environmentVariables)
                psi.Environment[key] = value;
        }

        var process = new System.Diagnostics.Process { StartInfo = psi };
        process.Start();
        return process;
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        _disposed = true;

        if (_process is not null)
        {
            try
            {
                if (!_process.HasExited)
                {
                    _process.StandardInput.Close();
                    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                    try
                    {
                        await _process.WaitForExitAsync(cts.Token);
                    }
                    catch (OperationCanceledException)
                    {
                        _process.Kill(entireProcessTree: true);
                    }
                }
            }
            catch
            {
                // Best effort cleanup
            }
            finally
            {
                _process.Dispose();
            }
        }

        _semaphore.Dispose();
    }
}
