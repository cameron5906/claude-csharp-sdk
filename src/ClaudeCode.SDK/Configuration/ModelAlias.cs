namespace ClaudeCode.SDK.Configuration;

public enum ModelAlias
{
    Sonnet,
    Opus,
    Haiku
}

public static class ModelAliasExtensions
{
    public static string ToModelString(this ModelAlias alias) => alias switch
    {
        ModelAlias.Sonnet => "sonnet",
        ModelAlias.Opus => "opus",
        ModelAlias.Haiku => "haiku",
        _ => throw new ArgumentOutOfRangeException(nameof(alias), alias, "Unknown model alias")
    };
}
