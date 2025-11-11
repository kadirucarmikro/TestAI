using TestAI.Domain.Entities;
using TestAI.Infrastructure.Storage;
using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class SuiteDeleteCommandHandler : ICommandHandler
{
    private readonly TestSuiteRepository _storage;

    public SuiteDeleteCommandHandler(TestSuiteRepository storage)
    {
        _storage = storage;
    }

    public async Task ExecuteAsync(string[] args)
    {
        var name = ArgumentParser.GetArgValue(args, "--name");
        var idStr = ArgumentParser.GetArgValue(args, "--id");

        TestSuite? suite = null;

        if (!string.IsNullOrEmpty(name))
        {
            suite = await _storage.GetByNameAsync(name);
        }
        else if (!string.IsNullOrEmpty(idStr))
        {
            if (Guid.TryParse(idStr, out var id))
            {
                suite = await _storage.GetByIdAsync(id);
            }
            else
            {
                Console.WriteLine("❌ Invalid GUID format for --id");
                return;
            }
        }
        else
        {
            Console.WriteLine("❌ Either --name or --id is required");
            return;
        }

        if (suite == null)
        {
            Console.WriteLine("❌ Test suite not found.");
            return;
        }

        var deleted = await _storage.DeleteAsync(suite.Id);
        
        if (deleted)
        {
            Console.WriteLine($"✅ Test suite '{suite.Name}' deleted successfully.");
        }
        else
        {
            Console.WriteLine($"❌ Failed to delete test suite.");
        }
    }
}

