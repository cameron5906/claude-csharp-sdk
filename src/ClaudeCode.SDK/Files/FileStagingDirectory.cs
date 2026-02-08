namespace ClaudeCode.SDK.Files;

/// <summary>
/// Creates a temporary directory, materializes files into it, and cleans up on dispose.
/// The directory path is passed to the CLI via --add-dir.
/// </summary>
public sealed class FileStagingDirectory : IAsyncDisposable
{
    private readonly string _path;
    private bool _disposed;

    private FileStagingDirectory(string path)
    {
        _path = path;
    }

    public string Path => _path;

    public static async Task<FileStagingDirectory> CreateAsync(
        IEnumerable<ClaudeFile> files,
        CancellationToken ct)
    {
        var tempDir = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "claudecode-sdk",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(tempDir);

        var staging = new FileStagingDirectory(tempDir);

        try
        {
            foreach (var file in files)
            {
                var destPath = System.IO.Path.Combine(tempDir, file.Name);

                // Ensure subdirectory exists for nested file names
                var destDir = System.IO.Path.GetDirectoryName(destPath);
                if (destDir is not null)
                    Directory.CreateDirectory(destDir);

                await file.Source.MaterializeAsync(destPath, ct);
            }
        }
        catch
        {
            await staging.DisposeAsync();
            throw;
        }

        return staging;
    }

    public ValueTask DisposeAsync()
    {
        if (_disposed) return ValueTask.CompletedTask;
        _disposed = true;

        try
        {
            if (Directory.Exists(_path))
                Directory.Delete(_path, recursive: true);
        }
        catch
        {
            // Best effort cleanup
        }

        return ValueTask.CompletedTask;
    }
}
