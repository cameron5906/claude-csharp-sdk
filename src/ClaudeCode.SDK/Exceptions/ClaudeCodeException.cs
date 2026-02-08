namespace ClaudeCode.SDK.Exceptions;

public class ClaudeCodeException : Exception
{
    public ClaudeCodeException(string message) : base(message) { }
    public ClaudeCodeException(string message, Exception? innerException) : base(message, innerException) { }
}
