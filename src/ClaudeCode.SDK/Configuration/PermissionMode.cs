namespace ClaudeCode.SDK.Configuration;

public enum PermissionMode
{
    Default,
    AcceptEdits,
    Plan,
    Delegate,
    DontAsk,
    BypassPermissions
}

public static class PermissionModeExtensions
{
    public static string ToCliFlag(this PermissionMode mode) => mode switch
    {
        PermissionMode.Default => "default",
        PermissionMode.AcceptEdits => "accept-edits",
        PermissionMode.Plan => "plan",
        PermissionMode.Delegate => "delegate",
        PermissionMode.DontAsk => "dont-ask",
        PermissionMode.BypassPermissions => "bypass-permissions",
        _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown permission mode")
    };
}
