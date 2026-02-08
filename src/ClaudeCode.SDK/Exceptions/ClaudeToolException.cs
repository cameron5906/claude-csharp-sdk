namespace ClaudeCode.SDK.Exceptions;

public sealed class ClaudeToolException : ClaudeCodeException
{
    public string ToolName { get; }

    public ClaudeToolException(string toolName, string message, Exception? innerException = null)
        : base(message, innerException)
    {
        ToolName = toolName;
    }
}
