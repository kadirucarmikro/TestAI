using TestAI.Domain.Interfaces;
using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class DeleteCommandHandler : ICommandHandler
{
    private readonly ITestScenarioRepository _storage;

    public DeleteCommandHandler(ITestScenarioRepository storage)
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

        var deleted = await _storage.DeleteAsync(id);
        
        if (deleted)
        {
            Console.WriteLine($"✅ Test scenario {id} deleted successfully.");
        }
        else
        {
            Console.WriteLine($"❌ Test scenario with ID {id} not found.");
        }
    }
}

