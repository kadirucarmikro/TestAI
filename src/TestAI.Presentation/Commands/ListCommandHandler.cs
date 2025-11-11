using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;
using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class ListCommandHandler : ICommandHandler
{
    private readonly ITestScenarioRepository _storage;

    public ListCommandHandler(ITestScenarioRepository storage)
    {
        _storage = storage;
    }

    public async Task ExecuteAsync(string[] args)
    {
        var scenarios = await _storage.GetAllAsync();
        
        // Apply filter if provided
        var filterStr = ArgumentParser.GetArgValue(args, "--filter");
        if (!string.IsNullOrEmpty(filterStr))
        {
            scenarios = ApplyFilter(scenarios, filterStr);
        }
        
        if (scenarios.Count == 0)
        {
            Console.WriteLine("No test scenarios found.");
            if (!string.IsNullOrEmpty(filterStr))
            {
                Console.WriteLine($"No scenarios match filter: {filterStr}");
            }
            else
            {
                Console.WriteLine("Create one with: dotnet run -- generate --name <name> --endpoint <url>");
            }
            return;
        }

        Console.WriteLine($"\n📋 Found {scenarios.Count} test scenario(s):\n");
        Console.WriteLine($"{"ID",-36} {"Name",-30} {"Endpoint",-40} {"Framework",-10} {"Created"}");
        Console.WriteLine(new string('-', 120));

        foreach (var scenario in scenarios.OrderByDescending(s => s.CreatedAt))
        {
            var createdDate = scenario.CreatedAt == DateTime.MinValue 
                ? "N/A" 
                : scenario.CreatedAt.ToString("yyyy-MM-dd HH:mm");
            
            Console.WriteLine($"{scenario.Id,-36} {scenario.Name,-30} {scenario.ApiEndpoint,-40} {scenario.Framework,-10} {createdDate}");
        }
        
        Console.WriteLine($"\n💡 Use 'dotnet run -- show --id <id>' to see details");
        Console.WriteLine($"💡 Use 'dotnet run -- run --id <id>' to execute a scenario");
        Console.WriteLine($"💡 Use 'dotnet run -- search --name <name>' to search scenarios");
    }

    private static List<TestScenario> ApplyFilter(List<TestScenario> scenarios, string filterStr)
    {
        // Filter format: "name:value" or "endpoint:value" or "framework:value"
        var parts = filterStr.Split(':', 2);
        if (parts.Length != 2)
        {
            return scenarios;
        }
        
        var filterType = parts[0].ToLower().Trim();
        var filterValue = parts[1].Trim();
        
        return filterType switch
        {
            "name" => scenarios.Where(s => s.Name.Contains(filterValue, StringComparison.OrdinalIgnoreCase)).ToList(),
            "endpoint" => scenarios.Where(s => s.ApiEndpoint.Contains(filterValue, StringComparison.OrdinalIgnoreCase)).ToList(),
            "framework" => scenarios.Where(s => s.Framework.ToString().Equals(filterValue, StringComparison.OrdinalIgnoreCase)).ToList(),
            "apitype" or "api-type" => scenarios.Where(s => s.ApiType.ToString().Equals(filterValue, StringComparison.OrdinalIgnoreCase)).ToList(),
            _ => scenarios
        };
    }
}

