namespace ClaudeCode.SDK.Tools;

public sealed class ToolPermissionsBuilder
{
    private readonly ToolPermissions _permissions = new();

    public ToolPermissionsBuilder WithMode(ToolPermissionMode mode)
    {
        _permissions.Mode = mode;
        return this;
    }

    public ToolPermissionsBuilder Allow(params string[] tools)
    {
        _permissions.AllowedTools.AddRange(tools);
        return this;
    }

    public ToolPermissionsBuilder Deny(params string[] tools)
    {
        _permissions.DeniedTools.AddRange(tools);
        return this;
    }

    internal ToolPermissions Build() => _permissions;
}
