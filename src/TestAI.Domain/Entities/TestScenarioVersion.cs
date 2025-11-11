namespace TestAI.Domain.Entities;

public class TestScenarioVersion
{
    public Guid Id { get; set; }
    public Guid ScenarioId { get; set; }
    public int VersionNumber { get; set; }
    public string TestCode { get; set; } = string.Empty;
    public string? ChangeDescription { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
}

