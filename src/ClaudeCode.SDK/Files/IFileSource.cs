namespace ClaudeCode.SDK.Files;

public interface IFileSource
{
    Task MaterializeAsync(string destinationPath, CancellationToken ct);
}
