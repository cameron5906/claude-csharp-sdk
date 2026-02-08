using ClaudeCode.SDK.Process;
using ClaudeCode.SDK.Sessions;
using ClaudeCode.SDK.StructuredOutput;
using ClaudeCode.SDK.StructuredOutput.Schema;
using FluentAssertions;
using NSubstitute;

namespace ClaudeCode.SDK.Tests.Sessions;

public class ClaudeSessionRawTests
{
    private readonly ICliExecutor _executor = Substitute.For<ICliExecutor>();
    private readonly IJsonSchemaGenerator _schemaGenerator = new ReflectionSchemaGenerator();

    private ClaudeSession CreateSession(ClaudeSessionData? sessionData = null)
    {
        var options = new ClaudeCodeOptions();
        var pipeline = new StructuredOutputPipeline(_schemaGenerator, options.StructuredOutput);
        return new ClaudeSession(
            _executor, options, pipeline,
            sessionData ?? new ClaudeSessionData { SessionId = "test-session" },
            null, null);
    }

    [Fact]
    public async Task Response_ReturnsMetadata()
    {
        var cliResponse = new CliResponse
        {
            Result = "Hello from Claude",
            SessionId = "sess-123",
            TotalCostUsd = 0.03m,
            DurationMs = 1000,
            DurationApiMs = 800,
            NumTurns = 2,
            IsError = false,
            Usage = new CliUsage
            {
                InputTokens = 150,
                OutputTokens = 75,
                CacheReadTokens = 10,
                CacheCreationTokens = 5,
                CostUsd = 0.025m
            }
        };

        _executor.ExecuteAsync(Arg.Any<string[]>(), Arg.Any<string?>(), Arg.Any<IDictionary<string, string>?>(), Arg.Any<CancellationToken>())
            .Returns(cliResponse);

        await using var session = CreateSession();
        var response = await session.Response("test prompt");

        response.Result.Should().Be("Hello from Claude");
        response.SessionId.Should().Be("sess-123");
        response.TotalCostUsd.Should().Be(0.03m);
        response.DurationMs.Should().Be(1000);
        response.DurationApiMs.Should().Be(800);
        response.NumTurns.Should().Be(2);
        response.IsError.Should().BeFalse();
        response.Usage.Should().NotBeNull();
        response.Usage!.InputTokens.Should().Be(150);
        response.Usage.OutputTokens.Should().Be(75);
    }

    [Fact]
    public async Task Response_UpdatesSessionId()
    {
        var cliResponse = new CliResponse
        {
            Result = "ok",
            SessionId = "new-session-id",
        };

        _executor.ExecuteAsync(Arg.Any<string[]>(), Arg.Any<string?>(), Arg.Any<IDictionary<string, string>?>(), Arg.Any<CancellationToken>())
            .Returns(cliResponse);

        var sessionData = new ClaudeSessionData { SessionId = "old-session-id" };
        await using var session = CreateSession(sessionData);

        var response = await session.Response("test");

        session.SessionId.Should().Be("new-session-id");
        response.SessionId.Should().Be("new-session-id");
    }

    [Fact]
    public async Task ResponseT_ReturnsTypedValueAndMetadata()
    {
        var cliResponse = new CliResponse
        {
            Result = "{\"name\":\"Claude\",\"age\":3}",
            SessionId = "sess-typed",
            TotalCostUsd = 0.05m,
            DurationMs = 1200,
            DurationApiMs = 1000,
            NumTurns = 1,
            IsError = false,
            Usage = new CliUsage
            {
                InputTokens = 100,
                OutputTokens = 50,
                CostUsd = 0.04m
            }
        };

        _executor.ExecuteAsync(Arg.Any<string[]>(), Arg.Any<string?>(), Arg.Any<IDictionary<string, string>?>(), Arg.Any<CancellationToken>())
            .Returns(cliResponse);

        await using var session = CreateSession();
        var response = await session.Response<TestPerson>("describe a person");

        response.Value.Should().NotBeNull();
        response.Value.Name.Should().Be("Claude");
        response.Value.Age.Should().Be(3);
        response.Result.Should().Be("{\"name\":\"Claude\",\"age\":3}");
        response.TotalCostUsd.Should().Be(0.05m);
        response.DurationMs.Should().Be(1200);
        response.Usage.Should().NotBeNull();
        response.Usage!.InputTokens.Should().Be(100);
    }

    [Fact]
    public async Task StructuredResponse_DelegatesToAskAsync()
    {
        var cliResponse = new CliResponse
        {
            Result = "same as ask",
            SessionId = "sess",
        };

        _executor.ExecuteAsync(Arg.Any<string[]>(), Arg.Any<string?>(), Arg.Any<IDictionary<string, string>?>(), Arg.Any<CancellationToken>())
            .Returns(cliResponse);

        await using var session = CreateSession();

        var askResult = await session.AskAsync("test");
        var structuredResult = await session.StructuredResponse("test");

        structuredResult.Should().Be(askResult);
    }

    [Fact]
    public async Task StructuredResponseT_DelegatesToAskAsyncT()
    {
        var cliResponse = new CliResponse
        {
            Result = "{\"name\":\"Test\",\"age\":1}",
            SessionId = "sess",
        };

        _executor.ExecuteAsync(Arg.Any<string[]>(), Arg.Any<string?>(), Arg.Any<IDictionary<string, string>?>(), Arg.Any<CancellationToken>())
            .Returns(cliResponse);

        await using var session = CreateSession();

        var result = await session.StructuredResponse<TestPerson>("test");

        result.Name.Should().Be("Test");
        result.Age.Should().Be(1);
    }

    public class TestPerson
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }
    }
}
