using TestAI.Infrastructure.Storage;

namespace TestAI.Presentation.Commands;

public class SuiteListCommandHandler : ICommandHandler
{
    private readonly TestSuiteRepository _storage;

    public SuiteListCommandHandler(TestSuiteRepository storage)
    {
        _storage = storage;
    }

    public async Task ExecuteAsync(string[] args)
    {
        var suites = await _storage.GetAllAsync();

        if (suites.Count == 0)
        {
            Console.WriteLine("No test suites found.");
            Console.WriteLine("Create one with: dotnet run -- suite create --name <name>");
            return;
        }

        Console.WriteLine($"\n📋 Found {suites.Count} test suite(s):\n");
        Console.WriteLine($"{"ID",-36} {"Name",-30} {"Scenarios",-12} {"Created"}");
        Console.WriteLine(new string('-', 100));

        foreach (var suite in suites.OrderByDescending(s => s.CreatedAt))
        {
            var createdDate = suite.CreatedAt == DateTime.MinValue 
                ? "N/A" 
                : suite.CreatedAt.ToString("yyyy-MM-dd HH:mm");
            
            Console.WriteLine($"{suite.Id,-36} {suite.Name,-30} {suite.ScenarioIds.Count,-12} {createdDate}");
        }

        Console.WriteLine($"\n💡 Use 'dotnet run -- suite show --name <name>' to see details");
        Console.WriteLine($"💡 Use 'dotnet run -- suite run --name <name>' to execute a suite");
    }
}

