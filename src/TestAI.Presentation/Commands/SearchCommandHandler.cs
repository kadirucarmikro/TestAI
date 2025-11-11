using TestAI.Domain.Interfaces;
using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class SearchCommandHandler : ICommandHandler
{
    private readonly ITestScenarioRepository _storage;

    public SearchCommandHandler(ITestScenarioRepository storage)
    {
        _storage = storage;
    }

    public async Task ExecuteAsync(string[] args)
    {
        var nameFilter = ArgumentParser.GetArgValue(args, "--name");
        var endpointFilter = ArgumentParser.GetArgValue(args, "--endpoint");
        
        if (string.IsNullOrEmpty(nameFilter) && string.IsNullOrEmpty(endpointFilter))
        {
            Console.WriteLine("❌ At least one search criteria is required (--name or --endpoint)");
            Console.WriteLine("Usage: dotnet run -- search --name <name> [--endpoint <url>]");
            return;
        }
        
        var allScenarios = await _storage.GetAllAsync();
        var filteredScenarios = allScenarios.AsEnumerable();
        
        if (!string.IsNullOrEmpty(nameFilter))
        {
            filteredScenarios = filteredScenarios.Where(s => 
                s.Name.Contains(nameFilter, StringComparison.OrdinalIgnoreCase));
        }
        
        if (!string.IsNullOrEmpty(endpointFilter))
        {
            filteredScenarios = filteredScenarios.Where(s => 
                s.ApiEndpoint.Contains(endpointFilter, StringComparison.OrdinalIgnoreCase));
        }
        
        var results = filteredScenarios.ToList();
        
        if (results.Count == 0)
        {
            Console.WriteLine("❌ No scenarios found matching the search criteria.");
            return;
        }
        
        Console.WriteLine($"\n🔍 Search Results ({results.Count} found):\n");
        Console.WriteLine($"{"ID",-36} {"Name",-30} {"Endpoint",-40} {"Framework",-10} {"Created"}");
        Console.WriteLine(new string('-', 120));

        foreach (var scenario in results.OrderByDescending(s => s.CreatedAt))
        {
            var createdDate = scenario.CreatedAt == DateTime.MinValue 
                ? "N/A" 
                : scenario.CreatedAt.ToString("yyyy-MM-dd HH:mm");
            
            Console.WriteLine($"{scenario.Id,-36} {scenario.Name,-30} {scenario.ApiEndpoint,-40} {scenario.Framework,-10} {createdDate}");
        }
        
        Console.WriteLine($"\n💡 Use 'dotnet run -- show --id <id>' to see details");
        Console.WriteLine($"💡 Use 'dotnet run -- run --id <id>' to execute a scenario");
    }
}

