namespace ClaudeCode.SDK.Exceptions;

public sealed class ClaudeStructuredOutputException : ClaudeCodeException
{
    public string? RawResponse { get; }
    public Type TargetType { get; }

    public ClaudeStructuredOutputException(string message, string? rawResponse, Type targetType, Exception? innerException = null)
        : base(message, innerException)
    {
        RawResponse = rawResponse;
        TargetType = targetType;
    }
}
