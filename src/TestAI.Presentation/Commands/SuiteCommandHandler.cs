using Microsoft.Extensions.DependencyInjection;

namespace TestAI.Presentation.Commands;

public class SuiteCommandHandler : ICommandHandler
{
    private readonly IServiceProvider _serviceProvider;

    public SuiteCommandHandler(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task ExecuteAsync(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("❌ Suite subcommand is required");
            PrintUsage();
            return;
        }

        var subCommand = args[1].ToLower();

        switch (subCommand)
        {
            case "create":
                await _serviceProvider.GetRequiredService<SuiteCreateCommandHandler>().ExecuteAsync(args);
                break;
            case "add":
                await _serviceProvider.GetRequiredService<SuiteAddCommandHandler>().ExecuteAsync(args);
                break;
            case "run":
                await _serviceProvider.GetRequiredService<SuiteRunCommandHandler>().ExecuteAsync(args);
                break;
            case "list":
                await _serviceProvider.GetRequiredService<SuiteListCommandHandler>().ExecuteAsync(args);
                break;
            case "show":
                await _serviceProvider.GetRequiredService<SuiteShowCommandHandler>().ExecuteAsync(args);
                break;
            case "delete":
                await _serviceProvider.GetRequiredService<SuiteDeleteCommandHandler>().ExecuteAsync(args);
                break;
            default:
                Console.WriteLine($"❌ Unknown suite subcommand: {subCommand}");
                PrintUsage();
                break;
        }
    }

    private static void PrintUsage()
    {
        Console.WriteLine("\nSuite Commands:");
        Console.WriteLine("  suite create --name <name> [--description <desc>]  - Create a new test suite");
        Console.WriteLine("  suite add --name <name> --ids <id1,id2,id3>        - Add scenarios to suite");
        Console.WriteLine("  suite run --name <name>                            - Run all scenarios in suite");
        Console.WriteLine("  suite list                                          - List all test suites");
        Console.WriteLine("  suite show --name <name> [--id <guid>]              - Show suite details");
        Console.WriteLine("  suite delete --name <name> [--id <guid>]           - Delete a test suite");
    }
}

