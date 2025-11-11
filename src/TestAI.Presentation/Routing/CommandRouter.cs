using Microsoft.Extensions.DependencyInjection;
using TestAI.Presentation.Commands;

namespace TestAI.Presentation.Routing;

public class CommandRouter
{
    private readonly Dictionary<string, Func<ICommandHandler>> _handlers;

    public CommandRouter(IServiceProvider serviceProvider)
    {
        _handlers = new Dictionary<string, Func<ICommandHandler>>(StringComparer.OrdinalIgnoreCase)
        {
            { "generate", () => serviceProvider.GetRequiredService<GenerateCommandHandler>() },
            { "list", () => serviceProvider.GetRequiredService<ListCommandHandler>() },
            { "search", () => serviceProvider.GetRequiredService<SearchCommandHandler>() },
            { "show", () => serviceProvider.GetRequiredService<ShowCommandHandler>() },
            { "run", () => serviceProvider.GetRequiredService<RunCommandHandler>() },
            { "run-all", () => serviceProvider.GetRequiredService<RunAllCommandHandler>() },
            { "run-batch", () => serviceProvider.GetRequiredService<RunBatchCommandHandler>() },
            { "execute", () => serviceProvider.GetRequiredService<ExecuteCommandHandler>() },
            { "delete", () => serviceProvider.GetRequiredService<DeleteCommandHandler>() },
            { "export", () => serviceProvider.GetRequiredService<ExportCommandHandler>() },
            { "import", () => serviceProvider.GetRequiredService<ImportCommandHandler>() },
            { "results", () => serviceProvider.GetRequiredService<ResultsCommandHandler>() },
            { "analyze", () => serviceProvider.GetRequiredService<AnalyzeCommandHandler>() },
            { "update", () => serviceProvider.GetRequiredService<UpdateCommandHandler>() },
            { "suite", () => serviceProvider.GetRequiredService<SuiteCommandHandler>() },
            { "report", () => serviceProvider.GetRequiredService<ReportCommandHandler>() },
            { "copy", () => serviceProvider.GetRequiredService<CopyCommandHandler>() },
            { "env", () => serviceProvider.GetRequiredService<EnvCommandHandler>() },
            { "template", () => serviceProvider.GetRequiredService<TemplateCommandHandler>() },
            { "version", () => serviceProvider.GetRequiredService<VersionCommandHandler>() },
            { "coverage", () => serviceProvider.GetRequiredService<CoverageCommandHandler>() }
        };
    }

    public async Task<bool> RouteAsync(string command, string[] args)
    {
        if (!_handlers.TryGetValue(command, out var handlerFactory))
        {
            return false;
        }

        var handler = handlerFactory();
        await handler.ExecuteAsync(args);
        return true;
    }

    public static void PrintUsage()
    {
        Console.WriteLine("TestAI - AI-powered test automation tool");
        Console.WriteLine("\nUsage:");
        Console.WriteLine("  generate --name <name> --endpoint <url> [options]  - Create a new test scenario");
        Console.WriteLine("  list [--filter <criteria>]                          - List all test scenarios");
        Console.WriteLine("  search --name <name> [--endpoint <url>]             - Search scenarios");
        Console.WriteLine("  show --id <guid>                                     - Show test scenario details");
        Console.WriteLine("  run --id <guid>                                      - Run a saved test scenario");
            Console.WriteLine("  run-all [--parallel]                                  - Run all test scenarios");
            Console.WriteLine("  run-batch --ids <id1,id2,id3> [--parallel]            - Run multiple scenarios");
        Console.WriteLine("  execute --endpoint <url> [options]                    - Execute a quick test");
        Console.WriteLine("  delete --id <guid>                                   - Delete a test scenario");
        Console.WriteLine("  export --file <path>                                - Export scenarios to JSON file");
        Console.WriteLine("  import --file <path>                                - Import scenarios from JSON file");
        Console.WriteLine("  results [--id <guid>]                                - Show test results");
        Console.WriteLine("  analyze                                               - Analyze test results");
        Console.WriteLine("  update --id <guid> --changes <description>           - Update a test scenario");
        Console.WriteLine("\nSuite Commands:");
        Console.WriteLine("  suite create --name <name> [--description <desc>]  - Create a new test suite");
        Console.WriteLine("  suite add --name <name> --ids <id1,id2,id3>        - Add scenarios to suite");
            Console.WriteLine("  suite run --name <name> [--parallel]                - Run all scenarios in suite");
        Console.WriteLine("  suite list                                          - List all test suites");
        Console.WriteLine("  suite show --name <name> [--id <guid>]              - Show suite details");
        Console.WriteLine("  suite delete --name <name> [--id <guid>]           - Delete a test suite");
        Console.WriteLine("  report [--format html] [--output <file>]           - Generate test report");
        Console.WriteLine("  copy --id <guid> --name <new-name>                  - Copy a test scenario");
        Console.WriteLine("\nEnvironment Commands:");
        Console.WriteLine("  env list                                            - List environment variables");
        Console.WriteLine("  env set --name <name> --value <value>              - Set environment variable");
        Console.WriteLine("  env get --name <name>                               - Get environment variable");
        Console.WriteLine("\nTemplate Commands:");
        Console.WriteLine("  template list                                        - List available templates");
        Console.WriteLine("  template generate --template <name> --name <name> --endpoint <url>");
        Console.WriteLine("                                                      - Generate scenario from template");
        Console.WriteLine("\nVersion Commands:");
        Console.WriteLine("  version list --id <guid>                            - List all versions of a scenario");
        Console.WriteLine("  version show --id <guid> --version <number>        - Show version details");
        Console.WriteLine("  version restore --id <guid> --version <number>     - Restore scenario to a version");
        Console.WriteLine("  coverage [--output <file>]                          - Generate test coverage report");
    }
}

