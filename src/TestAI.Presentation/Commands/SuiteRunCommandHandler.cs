using Microsoft.Extensions.DependencyInjection;
using TestAI.Application.UseCases;
using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;
using TestAI.Infrastructure.Storage;
using TestAI.Presentation.Helpers;
using TestResult = TestAI.Domain.Entities.TestResult;

namespace TestAI.Presentation.Commands;

public class SuiteRunCommandHandler : ICommandHandler
{
    private readonly IServiceProvider _serviceProvider;
    private readonly TestSuiteRepository _suiteStorage;
    private readonly ITestScenarioRepository _scenarioStorage;

    public SuiteRunCommandHandler(
        IServiceProvider serviceProvider,
        TestSuiteRepository suiteStorage,
        ITestScenarioRepository scenarioStorage)
    {
        _serviceProvider = serviceProvider;
        _suiteStorage = suiteStorage;
        _scenarioStorage = scenarioStorage;
    }

    public async Task ExecuteAsync(string[] args)
    {
        var suiteName = ArgumentParser.GetArgValue(args, "--name") ?? throw new ArgumentException("--name is required");

        var suite = await _suiteStorage.GetByNameAsync(suiteName);
        if (suite == null)
        {
            Console.WriteLine($"❌ Test suite '{suiteName}' not found.");
            Console.WriteLine($"💡 Create it with: dotnet run -- suite create --name {suiteName}");
            return;
        }

        if (suite.ScenarioIds.Count == 0)
        {
            Console.WriteLine($"❌ Test suite '{suiteName}' has no scenarios.");
            Console.WriteLine($"💡 Add scenarios with: dotnet run -- suite add --name {suiteName} --ids <id1,id2,id3>");
            return;
        }

        var useCase = _serviceProvider.GetRequiredService<ExecuteTestUseCase>();
        var scenarios = new List<TestScenario>();

        foreach (var scenarioId in suite.ScenarioIds)
        {
            var scenario = await _scenarioStorage.GetByIdAsync(scenarioId);
            if (scenario != null)
            {
                scenarios.Add(scenario);
            }
            else
            {
                Console.WriteLine($"⚠️  Warning: Scenario {scenarioId} not found, skipping...");
            }
        }

        if (scenarios.Count == 0)
        {
            Console.WriteLine($"❌ No valid scenarios found in suite '{suiteName}'.");
            return;
        }

        // Check for parallel execution flag
        var parallel = args.Contains("--parallel", StringComparer.OrdinalIgnoreCase);
        
        if (parallel && scenarios.Count > 1)
        {
            Console.WriteLine($"\n🚀 Running test suite: {suiteName} (parallel mode)");
        }
        else
        {
            Console.WriteLine($"\n🚀 Running test suite: {suiteName}");
        }
        Console.WriteLine($"📊 Scenarios: {scenarios.Count}\n");

        var startTime = DateTime.UtcNow;
        var results = new List<TestResult>();
        var successCount = 0;
        var failCount = 0;

        if (parallel && scenarios.Count > 1)
        {
            // Parallel execution
            var tasks = scenarios.Select(async (scenario, index) =>
            {
                try
                {
                    Console.WriteLine($"[{index + 1}/{scenarios.Count}] Running: {scenario.Name} ({scenario.ApiEndpoint})");
                    var result = await useCase.ExecuteAsync(scenario);
                    await _scenarioStorage.SaveTestResultAsync(result);
                    
                    var status = result.IsSuccess ? "✅ PASS" : "❌ FAIL";
                    Console.WriteLine($"  {status} - Status: {result.StatusCode ?? 0}, Time: {result.ExecutionTimeMs}ms");
                    
                    return result;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ❌ Error executing {scenario.Name}: {ex.Message}");
                    return new TestResult
                    {
                        Id = Guid.NewGuid(),
                        TestScenarioId = scenario.Id,
                        IsSuccess = false,
                        ErrorMessage = ex.Message,
                        ExecutedAt = DateTime.UtcNow
                    };
                }
            });
            
            results.AddRange(await Task.WhenAll(tasks));
            successCount = results.Count(r => r.IsSuccess);
            failCount = results.Count(r => !r.IsSuccess);
        }
        else
        {
            // Sequential execution
            for (int i = 0; i < scenarios.Count; i++)
            {
                var scenario = scenarios[i];
                try
                {
                    Console.WriteLine($"[{i + 1}/{scenarios.Count}] Running: {scenario.Name} ({scenario.ApiEndpoint})");

                    var result = await useCase.ExecuteAsync(scenario);
                    results.Add(result);
                    await _scenarioStorage.SaveTestResultAsync(result);

                    var status = result.IsSuccess ? "✅ PASS" : "❌ FAIL";
                    Console.WriteLine($"  {status} - Status: {result.StatusCode ?? 0}, Time: {result.ExecutionTimeMs}ms");

                    if (result.IsSuccess)
                        successCount++;
                    else
                        failCount++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ❌ Error: {ex.Message}");
                    failCount++;
                }
            }
        }
        
        var totalTime = (DateTime.UtcNow - startTime).TotalMilliseconds;

        Console.WriteLine($"\n{new string('=', 80)}");
        Console.WriteLine($"📊 Suite Execution Summary: {suiteName}");
        Console.WriteLine($"{new string('=', 80)}");
        Console.WriteLine($"Total:     {scenarios.Count}");
        Console.WriteLine($"✅ Passed: {successCount}");
        Console.WriteLine($"❌ Failed: {failCount}");
        Console.WriteLine($"Success Rate: {(scenarios.Count > 0 ? (successCount * 100.0 / scenarios.Count):0):F1}%");
        Console.WriteLine($"Total Time: {totalTime:F0}ms");
        if (parallel)
        {
            Console.WriteLine($"Mode: Parallel Execution");
        }
        Console.WriteLine($"\n💡 View detailed results with: dotnet run -- results");
    }
}

