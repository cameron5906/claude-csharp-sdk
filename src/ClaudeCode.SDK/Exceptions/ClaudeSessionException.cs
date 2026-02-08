namespace ClaudeCode.SDK.Exceptions;

public sealed class ClaudeSessionException : ClaudeCodeException
{
    public string? SessionId { get; }

    public ClaudeSessionException(string message, string? sessionId, Exception? innerException = null)
        : base(message, innerException)
    {
        SessionId = sessionId;
    }
}
