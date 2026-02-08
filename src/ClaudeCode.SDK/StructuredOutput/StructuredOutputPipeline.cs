using System.Text.Json;
using ClaudeCode.SDK.Exceptions;
using ClaudeCode.SDK.Process;
using ClaudeCode.SDK.StructuredOutput.Parsing;
using ClaudeCode.SDK.StructuredOutput.Schema;

namespace ClaudeCode.SDK.StructuredOutput;

/// <summary>
/// Orchestrates structured output: schema generation, CLI arg patching, response parsing, and retry logic.
/// </summary>
public sealed class StructuredOutputPipeline
{
    private readonly IJsonSchemaGenerator _schemaGenerator;
    private readonly StructuredOutputOptions _options;

    public StructuredOutputPipeline(IJsonSchemaGenerator schemaGenerator, StructuredOutputOptions options)
    {
        _schemaGenerator = schemaGenerator;
        _options = options;
    }

    /// <summary>
    /// Gets the JSON schema string for the --json-schema CLI flag.
    /// Returns null if UseJsonSchemaFlag is disabled.
    /// </summary>
    public string? GetJsonSchemaFlag<T>()
    {
        return _options.UseJsonSchemaFlag ? _schemaGenerator.GenerateSchema<T>() : null;
    }

    /// <summary>
    /// Gets the prompt suffix to append for structured output instructions.
    /// Returns null if AlwaysInjectPromptInstructions is disabled.
    /// </summary>
    public string? GetPromptSuffix<T>()
    {
        if (!_options.AlwaysInjectPromptInstructions) return null;

        var schema = _schemaGenerator.GenerateSchema<T>();
        return StructuredOutputPromptInjector.GeneratePromptSuffix(schema, typeof(T));
    }

    /// <summary>
    /// Gets the prompt suffix for retry attempts (always generated regardless of options).
    /// </summary>
    public string GetRetryPromptSuffix<T>()
    {
        var schema = _schemaGenerator.GenerateSchema<T>();
        return StructuredOutputPromptInjector.GeneratePromptSuffix(schema, typeof(T));
    }

    /// <summary>
    /// Parses a CLI response into the target type.
    /// </summary>
    public T ParseResponse<T>(CliResponse response)
    {
        return StructuredOutputParser.Parse<T>(response, _options.JsonSerializerOptions);
    }

    /// <summary>
    /// Executes a structured output request with retry logic.
    /// </summary>
    public async Task<T> ExecuteWithRetriesAsync<T>(
        Func<string?, string?, Task<CliResponse>> executeFunc,
        CancellationToken ct)
    {
        var (value, _) = await ExecuteWithRetriesAndResponseAsync<T>(executeFunc, ct);
        return value;
    }

    /// <summary>
    /// Executes a structured output request with retry logic, returning both the parsed value and the raw CLI response.
    /// </summary>
    internal async Task<(T Value, CliResponse Response)> ExecuteWithRetriesAndResponseAsync<T>(
        Func<string?, string?, Task<CliResponse>> executeFunc,
        CancellationToken ct)
    {
        var jsonSchema = GetJsonSchemaFlag<T>();
        var promptSuffix = GetPromptSuffix<T>();

        ClaudeStructuredOutputException? lastException = null;

        for (int attempt = 0; attempt <= _options.MaxRetries; attempt++)
        {
            ct.ThrowIfCancellationRequested();

            // On retry, always inject prompt instructions
            var currentPromptSuffix = attempt > 0 ? GetRetryPromptSuffix<T>() : promptSuffix;

            try
            {
                var response = await executeFunc(jsonSchema, currentPromptSuffix);
                var value = ParseResponse<T>(response);
                return (value, response);
            }
            catch (ClaudeStructuredOutputException ex)
            {
                lastException = ex;
            }
        }

        throw lastException ?? new ClaudeStructuredOutputException(
            "Structured output parsing failed after all retry attempts",
            null,
            typeof(T));
    }
}
