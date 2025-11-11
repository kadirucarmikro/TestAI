using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TestAI.Domain.Entities;
using TestAI.Domain.Enums;
using TestAI.Domain.Interfaces;

namespace TestAI.Application.UseCases;

public class ExecuteTestUseCase
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ExecuteTestUseCase> _logger;

    public ExecuteTestUseCase(IServiceProvider serviceProvider, ILogger<ExecuteTestUseCase> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    private ITestExecutor GetExecutor(ApiType apiType)
    {
        // Get all registered executors and select based on type name
        var executors = _serviceProvider.GetServices<ITestExecutor>().ToList();
        
        return apiType switch
        {
            ApiType.Rest => executors.FirstOrDefault(e => e.GetType().Name == "RestApiTestExecutor") 
                ?? throw new InvalidOperationException("RestApiTestExecutor not found"),
            ApiType.Soap => executors.FirstOrDefault(e => e.GetType().Name == "SoapApiTestExecutor") 
                ?? throw new InvalidOperationException("SoapApiTestExecutor not found"),
            _ => throw new NotSupportedException($"ApiType {apiType} is not supported")
        };
    }

    public async Task<TestResult> ExecuteAsync(
        TestScenario scenario,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Executing test scenario: {Id}", scenario.Id);

        var executor = GetExecutor(scenario.ApiType);
        var result = await executor.ExecuteAsync(scenario, cancellationToken);

        _logger.LogInformation("Test execution completed. Success: {Success}, Time: {Time}ms",
            result.IsSuccess, result.ExecutionTimeMs);

        return result;
    }

    public async Task<List<TestResult>> ExecuteBatchAsync(
        IEnumerable<TestScenario> scenarios,
        CancellationToken cancellationToken = default,
        bool parallel = false)
    {
        var scenariosList = scenarios.ToList();
        var results = new List<TestResult>();

        if (parallel && scenariosList.Count > 1)
        {
            // Parallel execution for better performance
            var tasks = scenariosList.Select(scenario => 
                Task.Run(async () => await ExecuteAsync(scenario, cancellationToken), cancellationToken));
            
            var parallelResults = await Task.WhenAll(tasks);
            results.AddRange(parallelResults);
        }
        else
        {
            // Sequential execution
            foreach (var scenario in scenariosList)
            {
                var result = await ExecuteAsync(scenario, cancellationToken);
                results.Add(result);
            }
        }

        return results;
    }
}

