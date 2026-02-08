namespace ClaudeCode.SDK.Configuration;

public enum OutputFormat
{
    Text,
    Json,
    StreamJson
}

public static class OutputFormatExtensions
{
    public static string ToCliFlag(this OutputFormat format) => format switch
    {
        OutputFormat.Text => "text",
        OutputFormat.Json => "json",
        OutputFormat.StreamJson => "stream-json",
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Unknown output format")
    };
}
