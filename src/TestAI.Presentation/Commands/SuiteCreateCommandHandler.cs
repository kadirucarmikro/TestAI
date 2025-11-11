using TestAI.Domain.Entities;
using TestAI.Infrastructure.Storage;
using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class SuiteCreateCommandHandler : ICommandHandler
{
    private readonly TestSuiteRepository _storage;

    public SuiteCreateCommandHandler(TestSuiteRepository storage)
    {
        _storage = storage;
    }

    public async Task ExecuteAsync(string[] args)
    {
        var name = ArgumentParser.GetArgValue(args, "--name") ?? throw new ArgumentException("--name is required");
        var description = ArgumentParser.GetArgValue(args, "--description") ?? string.Empty;

        // Check if suite with same name exists
        var existing = await _storage.GetByNameAsync(name);
        if (existing != null)
        {
            Console.WriteLine($"❌ A test suite with name '{name}' already exists.");
            Console.WriteLine($"💡 Use 'dotnet run -- suite show --name {name}' to view it");
            return;
        }

        var suite = new TestSuite
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = description,
            CreatedAt = DateTime.UtcNow
        };

        await _storage.SaveAsync(suite);

        Console.WriteLine($"✅ Test suite '{name}' created successfully!");
        Console.WriteLine($"📋 ID: {suite.Id}");
        Console.WriteLine($"💡 Add scenarios with: dotnet run -- suite add --name {name} --ids <id1,id2,id3>");
    }
}

