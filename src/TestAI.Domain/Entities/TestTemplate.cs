using TestAI.Domain.Enums;

namespace TestAI.Domain.Entities;

public class TestTemplate
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ApiType ApiType { get; set; }
    public TestFramework Framework { get; set; }
    public string HttpMethod { get; set; } = "GET";
    public string? DefaultEndpoint { get; set; }
    public string? DefaultRequestBody { get; set; }
    public Dictionary<string, string>? DefaultHeaders { get; set; }
    public string? PromptTemplate { get; set; }
}

