namespace ClaudeCode.SDK.Tools;

public sealed class ToolPermissions
{
    public ToolPermissionMode Mode { get; set; } = ToolPermissionMode.Default;
    public List<string> AllowedTools { get; set; } = [];
    public List<string> DeniedTools { get; set; } = [];
}
