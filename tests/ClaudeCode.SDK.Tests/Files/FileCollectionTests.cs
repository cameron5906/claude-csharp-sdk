using ClaudeCode.SDK.Files;
using FluentAssertions;

namespace ClaudeCode.SDK.Tests.Files;

public class FileCollectionTests
{
    [Fact]
    public void From_Params_ContainsAllFiles()
    {
        var file1 = new ClaudeFile("test1.txt", new ByteArrayFileSource([1, 2, 3]));
        var file2 = new ClaudeFile("test2.txt", new ByteArrayFileSource([4, 5, 6]));

        var collection = FileCollection.From(file1, file2);

        collection.Should().HaveCount(2);
    }

    [Fact]
    public void From_Enumerable_ContainsAllFiles()
    {
        var files = new List<ClaudeFile>
        {
            new("test1.txt", new ByteArrayFileSource([1])),
            new("test2.txt", new ByteArrayFileSource([2])),
        };

        var collection = FileCollection.From(files);
        collection.Should().HaveCount(2);
    }

    [Fact]
    public void Lazy_DefersCreation()
    {
        bool factoryCalled = false;

        var collection = FileCollection.Lazy(() =>
        {
            factoryCalled = true;
            return [new ClaudeFile("test.txt", new ByteArrayFileSource([1]))];
        });

        factoryCalled.Should().BeFalse();

        // Trigger enumeration
        collection.Should().HaveCount(1);
        factoryCalled.Should().BeTrue();
    }
}
