namespace ClaudeCode.SDK.Exceptions;

public sealed class ClaudeProcessException : ClaudeCodeException
{
    public int ExitCode { get; }
    public string? Output { get; }

    public ClaudeProcessException(string message, int exitCode, string? output, Exception? innerException = null)
        : base(message, innerException)
    {
        ExitCode = exitCode;
        Output = output;
    }
}
