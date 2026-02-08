using System.Text.RegularExpressions;

namespace ClaudeCode.SDK.StructuredOutput.Parsing;

/// <summary>
/// Static utilities to extract JSON from Claude's text responses.
/// </summary>
public static partial class JsonExtractor
{
    /// <summary>
    /// Attempts to extract JSON from text using multiple strategies.
    /// </summary>
    public static string? TryExtractJson(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;

        // Strategy 1: Text is already valid JSON
        var trimmed = text.Trim();
        if (IsLikelyJson(trimmed))
            return trimmed;

        // Strategy 2: Extract from ```json ... ``` markdown blocks
        var match = JsonCodeBlockRegex().Match(text);
        if (match.Success)
            return match.Groups[1].Value.Trim();

        // Strategy 3: Extract from generic ``` ... ``` code blocks
        match = GenericCodeBlockRegex().Match(text);
        if (match.Success)
        {
            var content = match.Groups[1].Value.Trim();
            if (IsLikelyJson(content))
                return content;
        }

        // Strategy 4: Find first balanced { } or [ ] in text
        return FindBalancedJson(text);
    }

    private static bool IsLikelyJson(string text)
    {
        return (text.StartsWith('{') && text.EndsWith('}'))
               || (text.StartsWith('[') && text.EndsWith(']'));
    }

    /// <summary>
    /// Finds the first balanced JSON object or array in the text,
    /// respecting string literals.
    /// </summary>
    internal static string? FindBalancedJson(string text)
    {
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == '{' || text[i] == '[')
            {
                var result = ExtractBalanced(text, i);
                if (result is not null)
                    return result;
            }
        }

        return null;
    }

    private static string? ExtractBalanced(string text, int startIndex)
    {
        var openChar = text[startIndex];
        var closeChar = openChar == '{' ? '}' : ']';
        var depth = 0;
        var inString = false;
        var escape = false;

        for (int i = startIndex; i < text.Length; i++)
        {
            var c = text[i];

            if (escape)
            {
                escape = false;
                continue;
            }

            if (c == '\\' && inString)
            {
                escape = true;
                continue;
            }

            if (c == '"')
            {
                inString = !inString;
                continue;
            }

            if (inString) continue;

            if (c == openChar)
                depth++;
            else if (c == closeChar)
            {
                depth--;
                if (depth == 0)
                    return text.Substring(startIndex, i - startIndex + 1);
            }
        }

        return null; // Unbalanced
    }

    [GeneratedRegex(@"```json\s*\n([\s\S]*?)\n\s*```", RegexOptions.Compiled)]
    private static partial Regex JsonCodeBlockRegex();

    [GeneratedRegex(@"```\s*\n([\s\S]*?)\n\s*```", RegexOptions.Compiled)]
    private static partial Regex GenericCodeBlockRegex();
}
