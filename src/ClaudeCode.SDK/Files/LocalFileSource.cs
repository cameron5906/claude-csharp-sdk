namespace ClaudeCode.SDK.Files;

public sealed class LocalFileSource : IFileSource
{
    private readonly string _sourcePath;

    public LocalFileSource(string sourcePath)
    {
        _sourcePath = sourcePath ?? throw new ArgumentNullException(nameof(sourcePath));
    }

    public Task MaterializeAsync(string destinationPath, CancellationToken ct)
    {
        File.Copy(_sourcePath, destinationPath, overwrite: true);
        return Task.CompletedTask;
    }
}
