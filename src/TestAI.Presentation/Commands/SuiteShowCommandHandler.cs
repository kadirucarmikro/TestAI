using TestAI.Domain.Entities;
using TestAI.Infrastructure.Storage;
using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class SuiteShowCommandHandler : ICommandHandler
{
    private readonly TestSuiteRepository _storage;

    public SuiteShowCommandHandler(TestSuiteRepository storage)
    {
        _storage = storage;
    }

    public async Task ExecuteAsync(string[] args)
    {
        var name = ArgumentParser.GetArgValue(args, "--name");
        var idStr = ArgumentParser.GetArgValue(args, "--id");

        TestSuite? suite = null;

        if (!string.IsNullOrEmpty(name))
        {
            suite = await _storage.GetByNameAsync(name);
        }
        else if (!string.IsNullOrEmpty(idStr))
        {
            if (Guid.TryParse(idStr, out var id))
            {
                suite = await _storage.GetByIdAsync(id);
            }
            else
            {
                Console.WriteLine("❌ Invalid GUID format for --id");
                return;
            }
        }
        else
        {
            Console.WriteLine("❌ Either --name or --id is required");
            Console.WriteLine("Usage: dotnet run -- suite show --name <name> OR --id <guid>");
            return;
        }

        if (suite == null)
        {
            Console.WriteLine("❌ Test suite not found.");
            return;
        }

        Console.WriteLine($"\n📋 Test Suite Details:");
        Console.WriteLine($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
        Console.WriteLine($"ID:          {suite.Id}");
        Console.WriteLine($"Name:        {suite.Name}");
        Console.WriteLine($"Description: {suite.Description}");
        Console.WriteLine($"Scenarios:   {suite.ScenarioIds.Count}");
        Console.WriteLine($"Created:     {suite.CreatedAt:yyyy-MM-dd HH:mm:ss}");
        if (suite.UpdatedAt.HasValue)
        {
            Console.WriteLine($"Updated:     {suite.UpdatedAt.Value:yyyy-MM-dd HH:mm:ss}");
        }

        if (suite.ScenarioIds.Count > 0)
        {
            Console.WriteLine($"\n📝 Scenario IDs:");
            foreach (var scenarioId in suite.ScenarioIds)
            {
                Console.WriteLine($"  - {scenarioId}");
            }
            Console.WriteLine($"\n💡 Run suite with: dotnet run -- suite run --name {suite.Name}");
        }
        else
        {
            Console.WriteLine($"\n💡 Add scenarios with: dotnet run -- suite add --name {suite.Name} --ids <id1,id2,id3>");
        }
    }
}

