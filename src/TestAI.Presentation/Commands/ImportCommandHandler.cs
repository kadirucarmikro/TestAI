using System.Text.Json;
using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;
using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class ImportCommandHandler : ICommandHandler
{
    private readonly ITestScenarioRepository _storage;

    public ImportCommandHandler(ITestScenarioRepository storage)
    {
        _storage = storage;
    }

    public async Task ExecuteAsync(string[] args)
    {
        try
        {
            var filePath = ArgumentParser.GetArgValue(args, "--file");
            
            if (string.IsNullOrWhiteSpace(filePath))
            {
                Console.WriteLine("❌ Error: --file parameter is required");
                Console.WriteLine("Usage: dotnet run -- import --file <path>");
                return;
            }
            
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"❌ Error: File not found: {filePath}");
                Console.WriteLine("Please check the file path and try again.");
                return;
            }
            
            var json = await File.ReadAllTextAsync(filePath);
            
            if (string.IsNullOrWhiteSpace(json))
            {
                Console.WriteLine("❌ Error: File is empty.");
                return;
            }
            
            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            
            List<TestScenario>? scenarios;
            try
            {
                scenarios = JsonSerializer.Deserialize<List<TestScenario>>(json, jsonOptions);
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"❌ Error: Invalid JSON format in file: {ex.Message}");
                return;
            }
            
            if (scenarios == null || scenarios.Count == 0)
            {
                Console.WriteLine("❌ Error: No valid scenarios found in file.");
                return;
            }
            
            var importedCount = 0;
            var updatedCount = 0;
            var errorCount = 0;
            
            foreach (var scenario in scenarios)
            {
                try
                {
                    if (scenario.Id == Guid.Empty)
                    {
                        scenario.Id = Guid.NewGuid();
                    }
                    
                    var existing = await _storage.GetByIdAsync(scenario.Id);
                    await _storage.SaveAsync(scenario);
                    
                    if (existing != null)
                    {
                        updatedCount++;
                    }
                    else
                    {
                        importedCount++;
                    }
                }
                catch (Exception ex)
                {
                    errorCount++;
                    Console.WriteLine($"⚠️  Warning: Failed to import scenario {scenario.Name}: {ex.Message}");
                }
            }
            
            Console.WriteLine($"✅ Import completed!");
            Console.WriteLine($"   📥 New scenarios: {importedCount}");
            Console.WriteLine($"   🔄 Updated scenarios: {updatedCount}");
            if (errorCount > 0)
            {
                Console.WriteLine($"   ⚠️  Errors: {errorCount}");
            }
            Console.WriteLine($"   📊 Total: {scenarios.Count}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error importing scenarios: {ex.Message}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"   Details: {ex.InnerException.Message}");
            }
        }
    }
}

