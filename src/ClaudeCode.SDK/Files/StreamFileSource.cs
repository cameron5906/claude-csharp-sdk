namespace ClaudeCode.SDK.Files;

public sealed class StreamFileSource : IFileSource
{
    private readonly Func<Stream> _streamFactory;

    public StreamFileSource(Func<Stream> streamFactory)
    {
        _streamFactory = streamFactory ?? throw new ArgumentNullException(nameof(streamFactory));
    }

    public StreamFileSource(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        _streamFactory = () => stream;
    }

    public async Task MaterializeAsync(string destinationPath, CancellationToken ct)
    {
        await using var source = _streamFactory();
        await using var destination = File.Create(destinationPath);
        await source.CopyToAsync(destination, ct);
    }
}
