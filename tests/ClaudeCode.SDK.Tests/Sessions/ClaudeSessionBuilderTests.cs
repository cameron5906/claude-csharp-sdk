using ClaudeCode.SDK.Process;
using ClaudeCode.SDK.Sessions;
using ClaudeCode.SDK.StructuredOutput.Schema;
using FluentAssertions;
using NSubstitute;
using ModelAlias = ClaudeCode.SDK.Configuration.ModelAlias;
using PermissionMode = ClaudeCode.SDK.Configuration.PermissionMode;

namespace ClaudeCode.SDK.Tests.Sessions;

public class ClaudeSessionBuilderTests
{
    private readonly ICliExecutor _executor = Substitute.For<ICliExecutor>();
    private readonly IJsonSchemaGenerator _schemaGenerator = new ReflectionSchemaGenerator();

    private ClaudeSessionBuilder CreateBuilder(ClaudeSessionData? sessionData = null)
    {
        return new ClaudeSessionBuilder(_executor, _schemaGenerator, new ClaudeCodeOptions(), sessionData);
    }

    [Fact]
    public async Task StartAsync_CreatesSession()
    {
        var builder = CreateBuilder();
        var session = await builder.StartAsync();

        session.Should().NotBeNull();
        session.SessionId.Should().NotBeNullOrEmpty();

        await session.DisposeAsync();
    }

    [Fact]
    public async Task StartAsync_WithExistingSessionData_RestoresSession()
    {
        var sessionData = new ClaudeSessionData
        {
            SessionId = "existing-session-123",
            SessionName = "Test Session",
        };

        var builder = CreateBuilder(sessionData);
        var session = await builder.StartAsync();

        session.SessionId.Should().Be("existing-session-123");

        await session.DisposeAsync();
    }

    [Fact]
    public void BuilderMethodChaining_Works()
    {
        var builder = CreateBuilder()
            .WithModel(ModelAlias.Opus)
            .WithChromeBrowsing()
            .WithSystemPrompt("You are a helper")
            .WithMaxTurns(10)
            .WithMaxBudget(5.00m)
            .WithPermissionMode(PermissionMode.AcceptEdits)
            .WithWebSearch()
            .WithVerbose()
            .WithNoSessionPersistence();

        builder.Should().NotBeNull();
    }

    [Fact]
    public void Interactive_SetsMode()
    {
        var builder = CreateBuilder().Interactive();
        builder.Should().NotBeNull();
    }

    [Fact]
    public async Task GetAwaiter_AllowsDirectAwait()
    {
        var builder = CreateBuilder();
        var session = await builder;

        session.Should().NotBeNull();
        await session.DisposeAsync();
    }
}
