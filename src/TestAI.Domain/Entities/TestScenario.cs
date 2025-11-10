namespace TestAI.Domain.Entities;

public class TestScenario
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TestCode { get; set; } = string.Empty;
    public Enums.TestFramework Framework { get; set; }
    public Enums.ApiType ApiType { get; set; }
    public string ApiEndpoint { get; set; } = string.Empty;
    public string HttpMethod { get; set; } = string.Empty;
    public string? RequestBody { get; set; }
    public Dictionary<string, string>? Headers { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? ClassName { get; set; }
    public string? MethodName { get; set; }
}

