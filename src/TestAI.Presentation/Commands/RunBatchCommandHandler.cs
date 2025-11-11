using Microsoft.Extensions.DependencyInjection;
using TestAI.Application.UseCases;
using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;
using TestAI.Presentation.Helpers;
using TestResult = TestAI.Domain.Entities.TestResult;

namespace TestAI.Presentation.Commands;

public class RunBatchCommandHandler : ICommandHandler
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ITestScenarioRepository _storage;

    public RunBatchCommandHandler(IServiceProvider serviceProvider, ITestScenarioRepository storage)
    {
        _serviceProvider = serviceProvider;
        _storage = storage;
    }

    public async Task ExecuteAsync(string[] args)
    {
        var useCase = _serviceProvider.GetRequiredService<ExecuteTestUseCase>();
        var idsStr = ArgumentParser.GetArgValue(args, "--ids") ?? throw new ArgumentException("--ids is required (comma-separated GUIDs)");
        
        var idStrings = idsStr.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var ids = new List<Guid>();
        
        foreach (var idStr in idStrings)
        {
            if (Guid.TryParse(idStr, out var id))
            {
                ids.Add(id);
            }
            else
            {
                Console.WriteLine($"⚠️  Warning: Invalid GUID format: {idStr}");
            }
        }
        
        if (ids.Count == 0)
        {
            Console.WriteLine("❌ No valid scenario IDs provided.");
            return;
        }
        
        var scenarios = new List<TestScenario>();
        foreach (var id in ids)
        {
            var scenario = await _storage.GetByIdAsync(id);
            if (scenario != null)
            {
                scenarios.Add(scenario);
            }
            else
            {
                Console.WriteLine($"⚠️  Warning: Scenario with ID {id} not found.");
            }
        }
        
        if (scenarios.Count == 0)
        {
            Console.WriteLine("❌ No valid scenarios found.");
            return;
        }
        
        // Check for parallel execution flag
        var parallel = args.Contains("--parallel", StringComparer.OrdinalIgnoreCase);
        
        if (parallel && scenarios.Count > 1)
        {
            Console.WriteLine($"\n🚀 Running {scenarios.Count} test scenario(s) in parallel...\n");
        }
        else
        {
            Console.WriteLine($"\n🚀 Running {scenarios.Count} test scenario(s)...\n");
        }
        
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
                    await _storage.SaveTestResultAsync(result);
                    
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
                    await _storage.SaveTestResultAsync(result);
                    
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
        Console.WriteLine($"📊 Batch Execution Summary");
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

