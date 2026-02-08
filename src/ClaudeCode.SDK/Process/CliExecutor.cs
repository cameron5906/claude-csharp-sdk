using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using ClaudeCode.SDK.Exceptions;

namespace ClaudeCode.SDK.Process;

public sealed class CliExecutor : ICliExecutor
{
    private readonly string _claudePath;

    public CliExecutor(string claudePath = "claude")
    {
        _claudePath = claudePath;
    }

    public async Task<CliResponse> ExecuteAsync(
        string[] args,
        string? stdinInput,
        IDictionary<string, string>? environmentVariables,
        CancellationToken ct)
    {
        var psi = CreateProcessStartInfo(args, environmentVariables);
        using var process = new System.Diagnostics.Process { StartInfo = psi };

        var stdoutBuilder = new StringBuilder();
        var stderrBuilder = new StringBuilder();

        process.OutputDataReceived += (_, e) =>
        {
            if (e.Data is not null) stdoutBuilder.AppendLine(e.Data);
        };
        process.ErrorDataReceived += (_, e) =>
        {
            if (e.Data is not null) stderrBuilder.AppendLine(e.Data);
        };

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        if (stdinInput is not null)
        {
            await process.StandardInput.WriteAsync(stdinInput);
            process.StandardInput.Close();
        }
        else
        {
            process.StandardInput.Close();
        }

        await process.WaitForExitAsync(ct);

        var stdout = stdoutBuilder.ToString().Trim();
        var stderr = stderrBuilder.ToString().Trim();

        if (process.ExitCode != 0)
        {
            throw new ClaudeProcessException(
                $"Claude CLI exited with code {process.ExitCode}: {stderr}",
                process.ExitCode,
                stderr);
        }

        if (string.IsNullOrWhiteSpace(stdout))
        {
            throw new ClaudeProcessException(
                "Claude CLI returned empty output",
                process.ExitCode,
                stderr);
        }

        try
        {
            return JsonSerializer.Deserialize<CliResponse>(stdout)
                   ?? throw new ClaudeProcessException("Failed to deserialize CLI response", process.ExitCode, stdout);
        }
        catch (JsonException ex)
        {
            throw new ClaudeProcessException(
                $"Failed to parse CLI JSON response: {ex.Message}",
                process.ExitCode,
                stdout,
                ex);
        }
    }

    public async IAsyncEnumerable<CliStreamEvent> StreamAsync(
        string[] args,
        string? stdinInput,
        IDictionary<string, string>? environmentVariables,
        [EnumeratorCancellation] CancellationToken ct)
    {
        var psi = CreateProcessStartInfo(args, environmentVariables);
        using var process = new System.Diagnostics.Process { StartInfo = psi };

        process.Start();

        if (stdinInput is not null)
        {
            await process.StandardInput.WriteAsync(stdinInput);
            process.StandardInput.Close();
        }
        else
        {
            process.StandardInput.Close();
        }

        var reader = process.StandardOutput;

        while (!ct.IsCancellationRequested)
        {
            var line = await reader.ReadLineAsync(ct);
            if (line is null)
                break;

            if (string.IsNullOrWhiteSpace(line))
                continue;

            CliStreamEvent? evt;
            try
            {
                evt = JsonSerializer.Deserialize<CliStreamEvent>(line);
            }
            catch (JsonException)
            {
                continue; // Skip non-JSON lines (e.g. verbose output)
            }

            if (evt is not null)
                yield return evt;
        }

        await process.WaitForExitAsync(ct);
    }

    private ProcessStartInfo CreateProcessStartInfo(string[] args, IDictionary<string, string>? environmentVariables)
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

        foreach (var arg in args)
            psi.ArgumentList.Add(arg);

        if (environmentVariables is not null)
        {
            foreach (var (key, value) in environmentVariables)
                psi.Environment[key] = value;
        }

        return psi;
    }
}
