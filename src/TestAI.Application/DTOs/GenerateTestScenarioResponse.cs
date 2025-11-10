using TestAI.Domain.Entities;

namespace TestAI.Application.DTOs;

public class GenerateTestScenarioResponse
{
    public TestScenario TestScenario { get; set; } = null!;
    public string GeneratedCode { get; set; } = string.Empty;
}

