namespace ClaudeCode.SDK.Tools.Http;

public sealed class HttpToolBuilder
{
    private string _name = "";
    private string _description = "";
    private HttpMethod _method = HttpMethod.Get;
    private string _endpoint = "";
    private readonly List<ToolParameter> _parameters = [];
    private readonly Dictionary<string, string> _headers = [];
    private string? _bodyTemplate;

    public HttpToolBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public HttpToolBuilder WithDescription(string description)
    {
        _description = description;
        return this;
    }

    public HttpToolBuilder WithEndpoint(HttpMethod method, string endpoint)
    {
        _method = method;
        _endpoint = endpoint;
        return this;
    }

    public HttpToolBuilder WithParameter(string name, string type, string? description = null, bool required = true)
    {
        _parameters.Add(new ToolParameter
        {
            Name = name,
            Type = type,
            Description = description,
            Required = required,
            ClrType = type switch
            {
                "string" => typeof(string),
                "integer" => typeof(int),
                "number" => typeof(double),
                "boolean" => typeof(bool),
                _ => typeof(string)
            }
        });
        return this;
    }

    public HttpToolBuilder WithHeader(string name, string value)
    {
        _headers[name] = value;
        return this;
    }

    public HttpToolBuilder WithBodyTemplate(string template)
    {
        _bodyTemplate = template;
        return this;
    }

    internal HttpToolDefinition Build()
    {
        if (string.IsNullOrEmpty(_name))
            throw new ArgumentException("Tool name is required");
        if (string.IsNullOrEmpty(_endpoint))
            throw new ArgumentException("Tool endpoint is required");

        return new HttpToolDefinition
        {
            Name = _name,
            Description = _description,
            Method = _method,
            Endpoint = _endpoint,
            Parameters = _parameters.ToList(),
            Headers = new Dictionary<string, string>(_headers),
            BodyTemplate = _bodyTemplate,
        };
    }
}
