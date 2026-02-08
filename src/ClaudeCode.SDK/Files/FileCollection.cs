using System.Collections;

namespace ClaudeCode.SDK.Files;

public sealed class FileCollection : IEnumerable<ClaudeFile>
{
    private readonly Lazy<IReadOnlyList<ClaudeFile>> _files;

    private FileCollection(Lazy<IReadOnlyList<ClaudeFile>> files)
    {
        _files = files;
    }

    public static FileCollection From(params ClaudeFile[] files)
    {
        var list = files.ToList().AsReadOnly();
        return new FileCollection(new Lazy<IReadOnlyList<ClaudeFile>>(list));
    }

    public static FileCollection From(IEnumerable<ClaudeFile> files)
    {
        var list = files.ToList().AsReadOnly();
        return new FileCollection(new Lazy<IReadOnlyList<ClaudeFile>>(list));
    }

    public static FileCollection Lazy(Func<IEnumerable<ClaudeFile>> factory)
    {
        return new FileCollection(new Lazy<IReadOnlyList<ClaudeFile>>(() => factory().ToList().AsReadOnly()));
    }

    public IEnumerator<ClaudeFile> GetEnumerator() => _files.Value.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
