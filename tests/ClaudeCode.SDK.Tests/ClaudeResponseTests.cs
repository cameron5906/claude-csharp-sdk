using ClaudeCode.SDK.Process;
using FluentAssertions;

namespace ClaudeCode.SDK.Tests;

public class ClaudeResponseTests
{
    [Fact]
    public void FromCliResponse_MapsAllFields()
    {
        var cliResponse = new CliResponse
        {
            Result = "Hello world",
            SessionId = "sess-123",
            TotalCostUsd = 0.05m,
            DurationMs = 1500,
            DurationApiMs = 1200,
            NumTurns = 3,
            IsError = false,
            Usage = new CliUsage
            {
                InputTokens = 100,
                OutputTokens = 50,
                CacheReadTokens = 20,
                CacheCreationTokens = 10,
                CostUsd = 0.04m
            }
        };

        var response = ClaudeResponse.FromCliResponse(cliResponse);

        response.Result.Should().Be("Hello world");
        response.SessionId.Should().Be("sess-123");
        response.TotalCostUsd.Should().Be(0.05m);
        response.DurationMs.Should().Be(1500);
        response.DurationApiMs.Should().Be(1200);
        response.NumTurns.Should().Be(3);
        response.IsError.Should().BeFalse();
        response.Usage.Should().NotBeNull();
        response.Usage!.InputTokens.Should().Be(100);
        response.Usage.OutputTokens.Should().Be(50);
        response.Usage.CacheReadTokens.Should().Be(20);
        response.Usage.CacheCreationTokens.Should().Be(10);
        response.Usage.CostUsd.Should().Be(0.04m);
    }

    [Fact]
    public void FromCliResponse_NullResult_DefaultsToEmpty()
    {
        var cliResponse = new CliResponse
        {
            Result = null,
            SessionId = "sess-456",
        };

        var response = ClaudeResponse.FromCliResponse(cliResponse);

        response.Result.Should().BeEmpty();
    }

    [Fact]
    public void FromCliResponse_NullUsage_MapsToNull()
    {
        var cliResponse = new CliResponse
        {
            Result = "test",
            SessionId = "sess-789",
            Usage = null
        };

        var response = ClaudeResponse.FromCliResponse(cliResponse);

        response.Usage.Should().BeNull();
    }

    [Fact]
    public void FromCliResponse_IsError_MapsCorrectly()
    {
        var cliResponse = new CliResponse
        {
            Result = "Error occurred",
            SessionId = "sess-err",
            IsError = true,
        };

        var response = ClaudeResponse.FromCliResponse(cliResponse);

        response.IsError.Should().BeTrue();
        response.Result.Should().Be("Error occurred");
    }

    [Fact]
    public void FromStreamEvent_MapsAllFields()
    {
        var evt = new CliStreamEvent
        {
            Type = "result",
            SessionId = "stream-sess-123",
            TotalCostUsd = 0.10m,
            DurationMs = 2000,
            DurationApiMs = 1800,
            NumTurns = 5,
            IsError = false,
            Usage = new CliUsage
            {
                InputTokens = 200,
                OutputTokens = 100,
                CacheReadTokens = 30,
                CacheCreationTokens = 15,
                CostUsd = 0.08m
            }
        };

        var response = ClaudeResponse.FromStreamEvent(evt, "Streamed result");

        response.Result.Should().Be("Streamed result");
        response.SessionId.Should().Be("stream-sess-123");
        response.TotalCostUsd.Should().Be(0.10m);
        response.DurationMs.Should().Be(2000);
        response.DurationApiMs.Should().Be(1800);
        response.NumTurns.Should().Be(5);
        response.IsError.Should().BeFalse();
        response.Usage.Should().NotBeNull();
        response.Usage!.InputTokens.Should().Be(200);
        response.Usage.OutputTokens.Should().Be(100);
    }

    [Fact]
    public void FromStreamEvent_NullSessionId_DefaultsToEmpty()
    {
        var evt = new CliStreamEvent
        {
            Type = "result",
            SessionId = null,
        };

        var response = ClaudeResponse.FromStreamEvent(evt, "result");

        response.SessionId.Should().BeEmpty();
    }

    [Fact]
    public void GenericResponse_CarriesValueAndMetadata()
    {
        var inner = ClaudeResponse.FromCliResponse(new CliResponse
        {
            Result = "{\"name\":\"test\"}",
            SessionId = "sess-typed",
            TotalCostUsd = 0.02m,
            DurationMs = 500,
            DurationApiMs = 400,
            NumTurns = 1,
            IsError = false,
            Usage = new CliUsage
            {
                InputTokens = 50,
                OutputTokens = 25,
                CostUsd = 0.01m
            }
        });

        var typedResponse = new ClaudeResponse<string>("parsed-value", inner);

        typedResponse.Value.Should().Be("parsed-value");
        typedResponse.Result.Should().Be("{\"name\":\"test\"}");
        typedResponse.SessionId.Should().Be("sess-typed");
        typedResponse.TotalCostUsd.Should().Be(0.02m);
        typedResponse.DurationMs.Should().Be(500);
        typedResponse.DurationApiMs.Should().Be(400);
        typedResponse.NumTurns.Should().Be(1);
        typedResponse.IsError.Should().BeFalse();
        typedResponse.Usage.Should().NotBeNull();
        typedResponse.Usage!.InputTokens.Should().Be(50);
    }

    [Fact]
    public void GenericResponse_IsAssignableToBaseClaudeResponse()
    {
        var inner = ClaudeResponse.FromCliResponse(new CliResponse
        {
            Result = "raw",
            SessionId = "sess",
        });

        ClaudeResponse baseRef = new ClaudeResponse<int>(42, inner);

        baseRef.Should().BeOfType<ClaudeResponse<int>>();
        baseRef.Result.Should().Be("raw");
    }
}
