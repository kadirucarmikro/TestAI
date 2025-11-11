using TestAI.Domain.Interfaces;
using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class ResultsCommandHandler : ICommandHandler
{
    private readonly ITestScenarioRepository _storage;

    public ResultsCommandHandler(ITestScenarioRepository storage)
    {
        _storage = storage;
    }

    public async Task ExecuteAsync(string[] args)
    {
        var idStr = ArgumentParser.GetArgValue(args, "--id");
        Guid? scenarioId = null;
        
        if (!string.IsNullOrEmpty(idStr))
        {
            if (!Guid.TryParse(idStr, out var id))
            {
                throw new ArgumentException("Invalid GUID format for --id");
            }
            scenarioId = id;
        }

        var results = await _storage.GetTestResultsAsync(scenarioId);
        
        if (results.Count == 0)
        {
            Console.WriteLine("No test results found.");
            return;
        }

        if (scenarioId.HasValue)
        {
            Console.WriteLine($"\n📊 Test Results for Scenario {scenarioId.Value}:\n");
        }
        else
        {
            Console.WriteLine($"\n📊 All Test Results ({results.Count}):\n");
        }

        Console.WriteLine($"{"Date",-20} {"Scenario ID",-36} {"Status",-10} {"Code",-6} {"Time (ms)",-10}");
        Console.WriteLine(new string('-', 100));

        foreach (var result in results.OrderByDescending(r => r.ExecutedAt))
        {
            var status = result.IsSuccess ? "✅ PASS" : "❌ FAIL";
            var date = result.ExecutedAt == DateTime.MinValue ? "N/A" : result.ExecutedAt.ToString("yyyy-MM-dd HH:mm:ss");
            Console.WriteLine($"{date,-20} {result.TestScenarioId,-36} {status,-10} {result.StatusCode ?? 0,-6} {result.ExecutionTimeMs,-10}");
        }
    }
}

