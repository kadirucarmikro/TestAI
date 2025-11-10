using TestAI.Domain.Enums;

namespace TestAI.Domain.ValueObjects;

public class ApiEndpoint
{
    public string Url { get; set; } = string.Empty;
    public ApiType Type { get; set; }
    public string? WsdlUrl { get; set; }
    public string? ServiceName { get; set; }
    public string? MethodName { get; set; }
    public Dictionary<string, string>? DefaultHeaders { get; set; }
    public int? TimeoutSeconds { get; set; }

    public ApiEndpoint(string url, ApiType type)
    {
        Url = url;
        Type = type;
    }
}

