namespace ClaudeCode.SDK.Tools;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class ClaudeToolAttribute : Attribute
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public bool RequiresConfirmation { get; set; }

    public ClaudeToolAttribute() { }

    public ClaudeToolAttribute(string name, string description)
    {
        Name = name;
        Description = description;
    }
}
