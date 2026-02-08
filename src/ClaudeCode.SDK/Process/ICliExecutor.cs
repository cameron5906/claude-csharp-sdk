namespace ClaudeCode.SDK.Process;

public interface ICliExecutor
{
    Task<CliResponse> ExecuteAsync(string[] args, string? stdinInput, IDictionary<string, string>? environmentVariables, CancellationToken ct);
    IAsyncEnumerable<CliStreamEvent> StreamAsync(string[] args, string? stdinInput, IDictionary<string, string>? environmentVariables, CancellationToken ct);
}
