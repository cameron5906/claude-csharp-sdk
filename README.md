# ClaudeCode.SDK

.NET SDK for Claude Code CLI — typed responses, sessions, streaming, custom tools, and structured output.

[![NuGet](https://img.shields.io/nuget/v/ClaudeCode.SDK.svg)](https://www.nuget.org/packages/ClaudeCode.SDK)
![.NET 8+](https://img.shields.io/badge/.NET-8.0%2B-blue)

## Install

```bash
dotnet add package ClaudeCode.SDK
```

**Prerequisites:** [Claude Code CLI](https://docs.anthropic.com/en/docs/claude-code) installed and authenticated with an API key.

## Quickstart

```csharp
using ClaudeCode.SDK;

var claude = new ClaudeCode();

// Simple string response
string answer = await claude.AskAsync("What is the capital of France?");

// Structured output — deserializes directly to your type
record Capital(string City, string Country, int Population);
var result = await claude.AskAsync<Capital>("What is the capital of France? Include population.");

// Full response with metadata (cost, tokens, duration)
ClaudeResponse response = await claude.Response("Explain quicksort");
Console.WriteLine($"{response.Result} (cost: ${response.TotalCostUsd})");
```

## Core Concepts

### Response Methods

| Method | Returns | Use when you need |
|--------|---------|-------------------|
| `AskAsync(prompt)` | `string` | Just the text answer |
| `AskAsync<T>(prompt)` | `T` | A deserialized C# object |
| `Response(prompt)` | `ClaudeResponse` | Text + cost, tokens, duration |
| `Response<T>(prompt)` | `ClaudeResponse<T>` | Typed object + metadata |
| `StreamAsync(prompt)` | `IAsyncEnumerable<string>` | Real-time token streaming (session only) |

### One-shot vs Sessions

**One-shot** methods on `ClaudeCode` (`AskAsync`, `Response`) spin up a fresh CLI process per call with no conversation memory. Use for independent queries.

**Sessions** maintain conversation context across multiple turns. Use when follow-up messages depend on prior context, or when you need streaming, custom tools, or file attachments.

## Sessions

### Basic multi-turn conversation

```csharp
var claude = new ClaudeCode();

await using var session = await claude.Session().StartAsync();

var reply1 = await session.AskAsync("My name is Alice.");
var reply2 = await session.AskAsync("What's my name?"); // Claude remembers "Alice"
```

### Session builder — fluent configuration

```csharp
await using var session = await claude.Session()
    .WithModel(ModelAlias.Opus)
    .WithMaxBudget(1.00m)
    .WithMaxTurns(10)
    .WithSystemPrompt("You are a helpful coding assistant.")
    .WithPermissionMode(PermissionMode.Plan)
    .WithWebSearch()
    .StartAsync();
```

### Interactive mode — persistent process, lower latency

```csharp
await using var session = await claude.Session()
    .Interactive()
    .StartAsync();

// Rapid back-and-forth without process startup overhead
var r1 = await session.AskAsync("Define a Person record.");
var r2 = await session.AskAsync("Now add an Age property.");
```

### Session persistence — save and restore conversations

```csharp
// Save session state
await using var session = await claude.Session().StartAsync();
await session.AskAsync("Remember: project deadline is March 15.");
ClaudeSessionData data = session.GetSessionData();
// Serialize `data` to your database/file

// Later — restore the session
await using var restored = await claude.Session(data).StartAsync();
var reply = await restored.AskAsync("When is the deadline?"); // Knows "March 15"
```

### Direct `await` on builder

```csharp
// Shorthand — await the builder directly instead of calling StartAsync()
await using var session = await claude.Session().WithModel(ModelAlias.Haiku);
```

## Streaming

```csharp
await using var session = await claude.Session().StartAsync();

await foreach (var token in session.StreamAsync("Write a haiku about .NET"))
{
    Console.Write(token);
}
```

## Structured Output

### Basic usage

```csharp
record WeatherForecast(string City, double TemperatureC, string Summary);

var forecast = await claude.AskAsync<WeatherForecast>(
    "What's the weather like in Seattle today?");
```

### Nested objects and collections

```csharp
record Author(string Name, List<Book> Books);
record Book(string Title, int Year);

var author = await claude.AskAsync<Author>(
    "Give me info about Isaac Asimov with his top 3 books.");
```

### How it works

The SDK generates a JSON schema from your C# type, passes it to Claude via the `--output-format json-schema` flag, and deserializes the response. If the response doesn't match the schema, it retries with prompt-injected instructions as a fallback.

### Configuration

Configure via DI options or `ClaudeCodeOptions.StructuredOutput`:

```csharp
builder.Services.AddClaudeCode(options =>
{
    options.StructuredOutput = new StructuredOutputOptions
    {
        MaxRetries = 2,
        UseJsonSchemaFlag = true,
        AlwaysInjectPromptInstructions = true,
        JsonSerializerOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }
    };
});
```

| Property | Default | Description |
|----------|---------|-------------|
| `UseJsonSchemaFlag` | `true` | Pass the JSON schema to Claude CLI's `--output-format` flag |
| `AlwaysInjectPromptInstructions` | `true` | Also inject schema instructions into the prompt text |
| `MaxRetries` | `1` | Retry count on deserialization failure |
| `JsonSerializerOptions` | `null` | Custom `System.Text.Json` serializer options |

## Custom Tools

### Attribute-based tools

```csharp
public class MathTools
{
    [ClaudeTool("add", "Add two numbers")]
    public int Add(
        [ClaudeToolParameter("First number")] int a,
        [ClaudeToolParameter("Second number")] int b)
        => a + b;

    [ClaudeTool("multiply", "Multiply two numbers")]
    public int Multiply(int a, int b) => a * b;
}

await using var session = await claude.Session()
    .WithTools(t => t.AddToolsFrom<MathTools>())
    .StartAsync();

var result = await session.AskAsync("What is 7 + 12?"); // Calls the Add tool
```

### Lambda/delegate tools

```csharp
await using var session = await claude.Session()
    .WithTools(t => t
        .AddTool("add", "Add two numbers", (int a, int b) => a + b)
        .AddTool("greet", "Greet a person", (string name) => $"Hello, {name}!"))
    .StartAsync();
```

### HTTP tools

```csharp
await using var session = await claude.Session()
    .WithTools(t => t.AddHttpTool(http => http
        .WithName("get_user")
        .WithDescription("Fetch a user by ID")
        .WithEndpoint(HttpMethod.Get, "https://api.example.com/users/{id}")
        .WithParameter("id", "string", "The user ID")
        .WithHeader("Authorization", "Bearer token123")))
    .StartAsync();
```

### Tool permissions

```csharp
await using var session = await claude.Session()
    .WithPermissions(p => p
        .Allow("Read", "Grep", "Glob")
        .Deny("Bash", "Write"))
    .StartAsync();
```

## File Attachments

### Creating files from different sources

```csharp
// From a local path
var file1 = new ClaudeFile("report.pdf", "/path/to/report.pdf");

// From a URI
var file2 = new ClaudeFile("data.csv", new Uri("https://example.com/data.csv"));

// From bytes
var file3 = new ClaudeFile("image.png", imageBytes);

// From a stream
var file4 = new ClaudeFile("log.txt", fileStream);
```

### FileCollection

```csharp
// Eager — files resolved immediately
var files = FileCollection.From(file1, file2, file3);

// Lazy — files resolved when the session starts
var lazyFiles = FileCollection.Lazy(() => Directory.GetFiles("/reports")
    .Select(path => new ClaudeFile(Path.GetFileName(path), path)));
```

### Attaching to a session

```csharp
await using var session = await claude.Session()
    .WithFiles(file1, file2)
    .StartAsync();

// Or with a FileCollection
await using var session2 = await claude.Session()
    .WithFiles(files)
    .StartAsync();

var summary = await session.AskAsync("Summarize these documents.");
```

## Configuration

### Global configuration on `ClaudeCode`

```csharp
var claude = new ClaudeCode()
    .WithModel(ModelAlias.Sonnet)
    .WithMaxBudget(5.00m)
    .WithMaxTurns(20)
    .WithSystemPrompt("You are a senior .NET engineer.")
    .WithPermissionMode(PermissionMode.AcceptEdits)
    .WithWebSearch()
    .WithChromeBrowsing()
    .WithEnvironment("MY_VAR", "value")
    .WithWorkingDirectory("/path/to/project")
    .WithMcpConfig("/path/to/mcp-config.json")
    .WithVerbose();
```

### Session-level overrides

Session builders inherit global config and can override any setting:

```csharp
await using var session = await claude.Session()
    .WithModel(ModelAlias.Haiku)      // Override model for this session
    .WithMaxBudget(0.50m)             // Tighter budget
    .WithSystemPrompt("Be concise.")  // Different persona
    .StartAsync();
```

### Permission modes

| Mode | Behavior |
|------|----------|
| `Default` | Prompt the user for each tool action |
| `AcceptEdits` | Auto-approve file edits, prompt for everything else |
| `Plan` | Allow read-only operations, prompt for modifications |
| `Delegate` | Allow delegating to sub-agents |
| `DontAsk` | Auto-approve all tool actions without prompting |
| `BypassPermissions` | Skip all permission checks entirely |

### Model aliases

| Alias | Resolves to |
|-------|-------------|
| `ModelAlias.Sonnet` | `"sonnet"` |
| `ModelAlias.Opus` | `"opus"` |
| `ModelAlias.Haiku` | `"haiku"` |

You can also pass any model string directly: `.WithModel("claude-sonnet-4-5-20250929")`

## Dependency Injection

### Basic registration

```csharp
builder.Services.AddClaudeCode(options =>
{
    options.Model = "sonnet";
    options.MaxBudgetUsd = 10.00m;
    options.SystemPrompt = "You are a helpful assistant.";
});
```

### Inject and use

```csharp
public class MyService(IClaudeCode claude)
{
    public async Task<string> GetAnswer(string question)
    {
        return await claude.AskAsync(question);
    }
}
```

### Custom session store

```csharp
builder.Services.AddClaudeCode<MyRedisSessionStore>(options =>
{
    options.Model = "opus";
});
```

Your store must implement `ISessionStore`:

```csharp
public interface ISessionStore
{
    Task SaveAsync(string key, ClaudeSessionData data, CancellationToken ct);
    Task<ClaudeSessionData?> LoadAsync(string key, CancellationToken ct);
    Task DeleteAsync(string key, CancellationToken ct);
}
```

### What gets registered

| Service | Lifetime | Description |
|---------|----------|-------------|
| `IClaudeCode` | Singleton | Main entry point |
| `ICliExecutor` | Singleton | Manages CLI process execution |
| `IJsonSchemaGenerator` | Singleton | Generates JSON schemas for structured output |
| `ISessionStore` | Transient | Session persistence (default: in-memory) |

## MCP Server Configuration

### External MCP config

Point Claude at an existing MCP configuration file:

```csharp
var claude = new ClaudeCode()
    .WithMcpConfig("/path/to/mcp-config.json");
```

### Self-hosting .NET tools via MCP

Expose your .NET tools as an MCP server so Claude can call them in a separate process:

```csharp
// Program.cs
using ClaudeCode.SDK.Tools.Server;

// If launched as an MCP server by Claude, serve tools and exit
if (await ClaudeMcpHost.TryServeAsync(args))
    return;

// Otherwise, normal app startup continues...
```

Configure the tool registry before serving:

```csharp
var registry = new ToolRegistry();
registry.AddToolsFromType<MathTools>();
ClaudeMcpHost.Configure(registry);

if (await ClaudeMcpHost.TryServeAsync(args))
    return;
```

## Error Handling

All exceptions inherit from `ClaudeCodeException`:

| Exception | Key Properties | Thrown when |
|-----------|---------------|------------|
| `ClaudeCodeException` | `Message` | Base exception for all SDK errors |
| `ClaudeProcessException` | `ExitCode`, `Output` | CLI process exits with non-zero code |
| `ClaudeSessionException` | `SessionId` | Session-level failures (start, resume, timeout) |
| `ClaudeStructuredOutputException` | `RawResponse`, `TargetType` | JSON deserialization fails after retries |
| `ClaudeToolException` | `ToolName` | Tool invocation or registration errors |

```csharp
try
{
    var result = await claude.AskAsync<MyType>("prompt");
}
catch (ClaudeStructuredOutputException ex)
{
    Console.WriteLine($"Failed to parse as {ex.TargetType.Name}: {ex.RawResponse}");
}
catch (ClaudeProcessException ex)
{
    Console.WriteLine($"CLI exited with code {ex.ExitCode}: {ex.Output}");
}
```

## API Reference

| Type | Description |
|------|-------------|
| `ClaudeCode` | Main entry point — one-shot queries and session factory |
| `IClaudeCode` | Interface for DI; exposes `AskAsync`, `Response`, `Session()` |
| `ClaudeSessionBuilder` | Fluent builder to configure and start sessions |
| `IClaudeSession` | Active session — `AskAsync`, `Response`, `StreamAsync` |
| `ClaudeResponse` | Response with metadata: `Result`, `TotalCostUsd`, `DurationMs`, `Usage` |
| `ClaudeResponse<T>` | Typed response with `Value` property + metadata |
| `ClaudeUsage` | Token breakdown: `InputTokens`, `OutputTokens`, `CacheReadTokens` |
| `ClaudeSessionData` | Serializable session state for persistence |
| `ClaudeCodeOptions` | All configuration options (model, budget, permissions, etc.) |
| `StructuredOutputOptions` | JSON schema generation and retry settings |
| `ClaudeFile` | File attachment (local, URI, bytes, or stream) |
| `FileCollection` | Collection of files with eager or lazy resolution |
| `ClaudeToolAttribute` | Mark methods as tools: `[ClaudeTool("name", "desc")]` |
| `ClaudeToolParameterAttribute` | Describe tool parameters: `[ClaudeToolParameter("desc")]` |
| `ClaudeToolsBuilder` | Fluent API for registering tools and permissions |
| `HttpToolBuilder` | Define HTTP-based tools (endpoint, params, headers) |
| `ToolPermissionsBuilder` | `Allow(...)` / `Deny(...)` tool access |
| `PermissionMode` | Enum: `Default`, `AcceptEdits`, `Plan`, `Delegate`, `DontAsk`, `BypassPermissions` |
| `ModelAlias` | Enum: `Sonnet`, `Opus`, `Haiku` |
| `ClaudeMcpHost` | Self-host .NET tools as an MCP server |
| `ISessionStore` | Interface for custom session persistence backends |

## Requirements

- .NET 8+
- [Claude Code CLI](https://docs.anthropic.com/en/docs/claude-code) installed and on PATH
- Claude API key configured (`claude auth login` or `ANTHROPIC_API_KEY` env var)
