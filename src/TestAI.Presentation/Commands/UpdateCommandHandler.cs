using Microsoft.Extensions.DependencyInjection;
using TestAI.Application.UseCases;
using TestAI.Domain.Interfaces;
using TestAI.Infrastructure.Storage;
using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class UpdateCommandHandler : ICommandHandler
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ITestScenarioRepository _storage;
    private readonly TestScenarioVersionRepository _versionStorage;

    public UpdateCommandHandler(
        IServiceProvider serviceProvider, 
        ITestScenarioRepository storage,
        TestScenarioVersionRepository versionStorage)
    {
        _serviceProvider = serviceProvider;
        _storage = storage;
        _versionStorage = versionStorage;
    }

    public async Task ExecuteAsync(string[] args)
    {
        var useCase = _serviceProvider.GetRequiredService<UpdateTestScenarioUseCase>();
        var idStr = ArgumentParser.GetArgValue(args, "--id") ?? throw new ArgumentException("--id is required");
        var changes = ArgumentParser.GetArgValue(args, "--changes") ?? throw new ArgumentException("--changes is required");
        
        if (!Guid.TryParse(idStr, out var id))
        {
            throw new ArgumentException("Invalid GUID format for --id");
        }

        var scenario = await _storage.GetByIdAsync(id);
        
        if (scenario == null)
        {
            Console.WriteLine($"❌ Test scenario with ID {id} not found.");
            Console.WriteLine("Use 'dotnet run -- list' to see all scenarios.");
            return;
        }

        Console.WriteLine($"Updating test scenario: {scenario.Name}...");
        
        // Save current version before updating
        await _versionStorage.SaveVersionAsync(scenario, changes);
        
        var updated = await useCase.ExecuteAsync(scenario, changes);
        
        // Save updated scenario
        await _storage.SaveAsync(updated);
        
        Console.WriteLine($"\n✅ Test scenario updated successfully!");
        Console.WriteLine($"\n💻 Updated Code:\n{updated.TestCode}");
    }
}

