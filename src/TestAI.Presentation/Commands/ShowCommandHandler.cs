using TestAI.Domain.Interfaces;
using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class ShowCommandHandler : ICommandHandler
{
    private readonly ITestScenarioRepository _storage;

    public ShowCommandHandler(ITestScenarioRepository storage)
    {
        _storage = storage;
    }

    public async Task ExecuteAsync(string[] args)
    {
        var idStr = ArgumentParser.GetArgValue(args, "--id") ?? throw new ArgumentException("--id is required");
        
        if (!Guid.TryParse(idStr, out var id))
        {
            throw new ArgumentException("Invalid GUID format for --id");
        }

        var scenario = await _storage.GetByIdAsync(id);
        
        if (scenario == null)
        {
            Console.WriteLine($"❌ Test scenario with ID {id} not found.");
            return;
        }

        Console.WriteLine($"\n📋 Test Scenario Details:");
        Console.WriteLine($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
        Console.WriteLine($"ID:          {scenario.Id}");
        Console.WriteLine($"Name:        {scenario.Name}");
        Console.WriteLine($"Description: {scenario.Description}");
        Console.WriteLine($"Endpoint:    {scenario.ApiEndpoint}");
        Console.WriteLine($"Method:      {scenario.HttpMethod}");
        Console.WriteLine($"API Type:    {scenario.ApiType}");
        Console.WriteLine($"Framework:   {scenario.Framework}");
        Console.WriteLine($"Created:     {scenario.CreatedAt:yyyy-MM-dd HH:mm:ss}");
        if (scenario.UpdatedAt.HasValue)
        {
            Console.WriteLine($"Updated:     {scenario.UpdatedAt.Value:yyyy-MM-dd HH:mm:ss}");
        }
        
        if (!string.IsNullOrEmpty(scenario.RequestBody))
        {
            Console.WriteLine($"\nRequest Body:\n{scenario.RequestBody}");
        }
        
        if (!string.IsNullOrEmpty(scenario.TestCode))
        {
            Console.WriteLine($"\nGenerated Test Code:\n{scenario.TestCode}");
        }
    }
}

