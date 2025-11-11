using TestAI.Domain.Interfaces;
using TestAI.Infrastructure.Storage;
using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class SuiteAddCommandHandler : ICommandHandler
{
    private readonly TestSuiteRepository _suiteStorage;
    private readonly ITestScenarioRepository _scenarioStorage;

    public SuiteAddCommandHandler(TestSuiteRepository suiteStorage, ITestScenarioRepository scenarioStorage)
    {
        _suiteStorage = suiteStorage;
        _scenarioStorage = scenarioStorage;
    }

    public async Task ExecuteAsync(string[] args)
    {
        var suiteName = ArgumentParser.GetArgValue(args, "--name") ?? throw new ArgumentException("--name is required");
        var idsStr = ArgumentParser.GetArgValue(args, "--ids") ?? throw new ArgumentException("--ids is required (comma-separated GUIDs)");

        var suite = await _suiteStorage.GetByNameAsync(suiteName);
        if (suite == null)
        {
            Console.WriteLine($"❌ Test suite '{suiteName}' not found.");
            Console.WriteLine($"💡 Create it with: dotnet run -- suite create --name {suiteName}");
            return;
        }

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

        var addedCount = 0;
        var notFoundCount = 0;

        foreach (var id in ids)
        {
            var scenario = await _scenarioStorage.GetByIdAsync(id);
            if (scenario == null)
            {
                Console.WriteLine($"⚠️  Warning: Scenario with ID {id} not found.");
                notFoundCount++;
                continue;
            }

            if (!suite.ScenarioIds.Contains(id))
            {
                suite.ScenarioIds.Add(id);
                addedCount++;
            }
        }

        if (addedCount > 0)
        {
            suite.UpdatedAt = DateTime.UtcNow;
            await _suiteStorage.SaveAsync(suite);
            Console.WriteLine($"✅ Added {addedCount} scenario(s) to suite '{suiteName}'");
            if (notFoundCount > 0)
            {
                Console.WriteLine($"⚠️  {notFoundCount} scenario(s) not found.");
            }
        }
        else
        {
            Console.WriteLine($"ℹ️  No new scenarios added. All scenarios may already be in the suite or not found.");
        }
    }
}

