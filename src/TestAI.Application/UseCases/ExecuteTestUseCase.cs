using Microsoft.Extensions.Logging;
using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;

namespace TestAI.Application.UseCases;

public class ExecuteTestUseCase
{
    private readonly ITestExecutor _testExecutor;
    private readonly ILogger<ExecuteTestUseCase> _logger;

    public ExecuteTestUseCase(ITestExecutor testExecutor, ILogger<ExecuteTestUseCase> logger)
    {
        _testExecutor = testExecutor;
        _logger = logger;
    }

    public async Task<TestResult> ExecuteAsync(
        TestScenario scenario,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Executing test scenario: {Id}", scenario.Id);

        var result = await _testExecutor.ExecuteAsync(scenario, cancellationToken);

        _logger.LogInformation("Test execution completed. Success: {Success}, Time: {Time}ms",
            result.IsSuccess, result.ExecutionTimeMs);

        return result;
    }

    public async Task<List<TestResult>> ExecuteBatchAsync(
        IEnumerable<TestScenario> scenarios,
        CancellationToken cancellationToken = default)
    {
        var results = new List<TestResult>();

        foreach (var scenario in scenarios)
        {
            var result = await ExecuteAsync(scenario, cancellationToken);
            results.Add(result);
        }

        return results;
    }
}

