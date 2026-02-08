using ClaudeCode.SDK.Sessions;
using ClaudeCode.SDK.Sessions.Persistence;
using FluentAssertions;

namespace ClaudeCode.SDK.Tests.Sessions;

public class InMemorySessionStoreTests
{
    [Fact]
    public async Task SaveAndLoad_RoundTrips()
    {
        var store = new InMemorySessionStore();
        var data = new ClaudeSessionData
        {
            SessionId = "test-123",
            SessionName = "Test",
            Metadata = { ["key"] = "value" }
        };

        await store.SaveAsync("my-key", data, CancellationToken.None);
        var loaded = await store.LoadAsync("my-key", CancellationToken.None);

        loaded.Should().NotBeNull();
        loaded!.SessionId.Should().Be("test-123");
        loaded.SessionName.Should().Be("Test");
        loaded.Metadata.Should().ContainKey("key");
    }

    [Fact]
    public async Task Load_NonExistent_ReturnsNull()
    {
        var store = new InMemorySessionStore();
        var result = await store.LoadAsync("nonexistent", CancellationToken.None);
        result.Should().BeNull();
    }

    [Fact]
    public async Task Delete_RemovesEntry()
    {
        var store = new InMemorySessionStore();
        var data = new ClaudeSessionData { SessionId = "test" };

        await store.SaveAsync("key", data, CancellationToken.None);
        await store.DeleteAsync("key", CancellationToken.None);

        var loaded = await store.LoadAsync("key", CancellationToken.None);
        loaded.Should().BeNull();
    }

    [Fact]
    public async Task Save_OverwritesExisting()
    {
        var store = new InMemorySessionStore();

        await store.SaveAsync("key", new ClaudeSessionData { SessionId = "v1" }, CancellationToken.None);
        await store.SaveAsync("key", new ClaudeSessionData { SessionId = "v2" }, CancellationToken.None);

        var loaded = await store.LoadAsync("key", CancellationToken.None);
        loaded!.SessionId.Should().Be("v2");
    }
}
