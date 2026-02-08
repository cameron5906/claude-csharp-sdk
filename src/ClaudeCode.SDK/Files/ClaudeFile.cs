namespace ClaudeCode.SDK.Files;

public sealed class ClaudeFile
{
    public string Name { get; }
    public IFileSource Source { get; }

    public ClaudeFile(string name, IFileSource source)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Source = source ?? throw new ArgumentNullException(nameof(source));
    }

    public ClaudeFile(string name, string localPath)
        : this(name, new LocalFileSource(localPath)) { }

    public ClaudeFile(string name, Uri uri, HttpClient? httpClient = null)
        : this(name, new RemoteFileSource(uri, httpClient)) { }

    public ClaudeFile(string name, byte[] data)
        : this(name, new ByteArrayFileSource(data)) { }

    public ClaudeFile(string name, Stream stream)
        : this(name, new StreamFileSource(stream)) { }
}
