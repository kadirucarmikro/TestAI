namespace TestAI.Domain.Entities;

public class TestResult
{
    public Guid Id { get; set; }
    public Guid TestScenarioId { get; set; }
    public TestScenario? TestScenario { get; set; }
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public int? StatusCode { get; set; }
    public string? ResponseBody { get; set; }
    public long ExecutionTimeMs { get; set; }
    public DateTime ExecutedAt { get; set; }
    public Dictionary<string, string>? ResponseHeaders { get; set; }
    public string? StackTrace { get; set; }
}

