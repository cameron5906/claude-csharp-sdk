using ClaudeCode.SDK.Files;
using FluentAssertions;

namespace ClaudeCode.SDK.Tests.Files;

public class FileStagingDirectoryTests
{
    [Fact]
    public async Task CreateAsync_MaterializesFiles()
    {
        var files = new[]
        {
            new ClaudeFile("test.txt", new ByteArrayFileSource("hello"u8.ToArray())),
            new ClaudeFile("subdir/nested.txt", new ByteArrayFileSource("world"u8.ToArray())),
        };

        await using var staging = await FileStagingDirectory.CreateAsync(files, CancellationToken.None);

        File.Exists(System.IO.Path.Combine(staging.Path, "test.txt")).Should().BeTrue();
        File.Exists(System.IO.Path.Combine(staging.Path, "subdir", "nested.txt")).Should().BeTrue();

        var content = await File.ReadAllTextAsync(System.IO.Path.Combine(staging.Path, "test.txt"));
        content.Should().Be("hello");
    }

    [Fact]
    public async Task DisposeAsync_CleansUpDirectory()
    {
        var files = new[] { new ClaudeFile("test.txt", new ByteArrayFileSource([1])) };

        string path;
        await using (var staging = await FileStagingDirectory.CreateAsync(files, CancellationToken.None))
        {
            path = staging.Path;
            Directory.Exists(path).Should().BeTrue();
        }

        Directory.Exists(path).Should().BeFalse();
    }
}
