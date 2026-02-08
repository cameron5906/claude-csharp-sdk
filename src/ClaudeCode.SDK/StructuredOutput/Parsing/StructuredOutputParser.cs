using System.Text.Json;
using ClaudeCode.SDK.Exceptions;
using ClaudeCode.SDK.Process;

namespace ClaudeCode.SDK.StructuredOutput.Parsing;

/// <summary>
/// Multi-strategy parser for extracting structured output from CLI responses.
/// </summary>
public static class StructuredOutputParser
{
    public static T Parse<T>(CliResponse response, JsonSerializerOptions? jsonOptions = null)
    {
        jsonOptions ??= new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        // Strategy 1: Try structured_output field from CLI response
        var structuredOutput = response.GetStructuredOutput();
        if (structuredOutput is not null)
        {
            try
            {
                var result = structuredOutput.Value.Deserialize<T>(jsonOptions);
                if (result is not null) return result;
            }
            catch (JsonException)
            {
                // Fall through to next strategy
            }
        }

        if (response.Result is null)
        {
            throw new ClaudeStructuredOutputException(
                $"Cannot parse structured output: response result is null",
                null,
                typeof(T));
        }

        // Strategy 2: Try parsing result field as raw JSON
        try
        {
            var result = JsonSerializer.Deserialize<T>(response.Result, jsonOptions);
            if (result is not null) return result;
        }
        catch (JsonException)
        {
            // Fall through to next strategy
        }

        // Strategy 3: Try extracting JSON from markdown in result
        var extractedJson = JsonExtractor.TryExtractJson(response.Result);
        if (extractedJson is not null)
        {
            try
            {
                var result = JsonSerializer.Deserialize<T>(extractedJson, jsonOptions);
                if (result is not null) return result;
            }
            catch (JsonException)
            {
                // Fall through to error
            }
        }

        throw new ClaudeStructuredOutputException(
            $"Failed to parse structured output as {typeof(T).Name}. " +
            $"Raw result: {Truncate(response.Result, 500)}",
            response.Result,
            typeof(T));
    }

    private static string Truncate(string text, int maxLength)
    {
        return text.Length <= maxLength ? text : text[..maxLength] + "...";
    }
}
