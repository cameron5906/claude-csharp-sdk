namespace ClaudeCode.SDK.Files;

public sealed class ByteArrayFileSource : IFileSource
{
    private readonly byte[] _data;

    public ByteArrayFileSource(byte[] data)
    {
        _data = data ?? throw new ArgumentNullException(nameof(data));
    }

    public Task MaterializeAsync(string destinationPath, CancellationToken ct)
    {
        return File.WriteAllBytesAsync(destinationPath, _data, ct);
    }
}
