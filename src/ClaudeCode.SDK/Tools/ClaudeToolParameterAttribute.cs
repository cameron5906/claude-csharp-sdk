namespace ClaudeCode.SDK.Tools;

[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false)]
public sealed class ClaudeToolParameterAttribute : Attribute
{
    public string? Description { get; set; }
    public bool Required { get; set; } = true;

    public ClaudeToolParameterAttribute() { }

    public ClaudeToolParameterAttribute(string description)
    {
        Description = description;
    }
}
