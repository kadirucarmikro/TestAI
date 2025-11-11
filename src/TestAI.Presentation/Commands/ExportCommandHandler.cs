using System.Text.Json;
using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;
using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class ExportCommandHandler : ICommandHandler
{
    private readonly ITestScenarioRepository _storage;

    public ExportCommandHandler(ITestScenarioRepository storage)
    {
        _storage = storage;
    }

    public async Task ExecuteAsync(string[] args)
    {
        var filePath = ArgumentParser.GetArgValue(args, "--file") ?? throw new ArgumentException("--file is required");
        
        var scenarios = await _storage.GetAllAsync();
        
        if (scenarios.Count == 0)
        {
            Console.WriteLine("❌ No scenarios to export.");
            return;
        }
        
        var jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        
        var json = JsonSerializer.Serialize(scenarios, jsonOptions);
        await File.WriteAllTextAsync(filePath, json);
        
        Console.WriteLine($"✅ Exported {scenarios.Count} scenario(s) to: {filePath}");
        Console.WriteLine($"💡 Import with: dotnet run -- import --file {filePath}");
    }
}

