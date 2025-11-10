using Microsoft.Extensions.Logging;
using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;

namespace TestAI.Application.UseCases;

public class UpdateTestScenarioUseCase
{
    private readonly IAIService _aiService;
    private readonly ILogger<UpdateTestScenarioUseCase> _logger;

    public UpdateTestScenarioUseCase(IAIService aiService, ILogger<UpdateTestScenarioUseCase> logger)
    {
        _aiService = aiService;
        _logger = logger;
    }

    public async Task<TestScenario> ExecuteAsync(
        TestScenario existingScenario,
        string changes,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating test scenario: {Id}", existingScenario.Id);

        var updatedCode = await _aiService.UpdateTestCodeAsync(
            existingScenario.TestCode,
            changes,
            cancellationToken);

        existingScenario.TestCode = updatedCode;
        existingScenario.UpdatedAt = DateTime.UtcNow;

        _logger.LogInformation("Test scenario updated successfully: {Id}", existingScenario.Id);

        return existingScenario;
    }
}

