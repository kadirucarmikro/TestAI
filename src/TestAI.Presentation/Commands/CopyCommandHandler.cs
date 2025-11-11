using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;
using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class CopyCommandHandler : ICommandHandler
{
    private readonly ITestScenarioRepository _storage;

    public CopyCommandHandler(ITestScenarioRepository storage)
    {
        _storage = storage;
    }

    public async Task ExecuteAsync(string[] args)
    {
        var idStr = ArgumentParser.GetArgValue(args, "--id") ?? throw new ArgumentException("--id is required");
        var newName = ArgumentParser.GetArgValue(args, "--name") ?? throw new ArgumentException("--name is required");

        if (!Guid.TryParse(idStr, out var id))
        {
            throw new ArgumentException("Invalid GUID format for --id");
        }

        var originalScenario = await _storage.GetByIdAsync(id);
        if (originalScenario == null)
        {
            Console.WriteLine($"❌ Test scenario with ID {id} not found.");
            return;
        }

        // Create a copy with new ID and name
        var copiedScenario = new TestScenario
        {
            Id = Guid.NewGuid(),
            Name = newName,
            Description = originalScenario.Description,
            TestCode = originalScenario.TestCode,
            Framework = originalScenario.Framework,
            ApiType = originalScenario.ApiType,
            ApiEndpoint = originalScenario.ApiEndpoint,
            HttpMethod = originalScenario.HttpMethod,
            RequestBody = originalScenario.RequestBody,
            Headers = originalScenario.Headers != null 
                ? new Dictionary<string, string>(originalScenario.Headers) 
                : null,
            CreatedAt = DateTime.UtcNow,
            ClassName = originalScenario.ClassName,
            MethodName = originalScenario.MethodName
        };

        await _storage.SaveAsync(copiedScenario);

        Console.WriteLine($"✅ Test scenario copied successfully!");
        Console.WriteLine($"📋 Original ID: {originalScenario.Id}");
        Console.WriteLine($"📋 New ID: {copiedScenario.Id}");
        Console.WriteLine($"📝 New Name: {copiedScenario.Name}");
        Console.WriteLine($"\n💡 Run with: dotnet run -- run --id {copiedScenario.Id}");
    }
}

