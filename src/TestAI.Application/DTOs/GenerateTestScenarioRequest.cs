using TestAI.Domain.Enums;

namespace TestAI.Application.DTOs;

public class GenerateTestScenarioRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ApiEndpoint { get; set; } = string.Empty;
    public ApiType ApiType { get; set; }
    public TestFramework Framework { get; set; }
    public string HttpMethod { get; set; } = "GET";
    public string? RequestBody { get; set; }
    public Dictionary<string, string>? Headers { get; set; }
    public string? ClassName { get; set; }
    public string? MethodName { get; set; }
}

