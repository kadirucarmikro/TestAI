using TestAI.Domain.Interfaces;
using TestAI.Infrastructure.Reports;
using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class CoverageCommandHandler : ICommandHandler
{
    private readonly ITestScenarioRepository _scenarioStorage;
    private readonly CoverageReportGenerator _reportGenerator;

    public CoverageCommandHandler(ITestScenarioRepository scenarioStorage)
    {
        _scenarioStorage = scenarioStorage;
        _reportGenerator = new CoverageReportGenerator();
    }

    public async Task ExecuteAsync(string[] args)
    {
        var scenarios = await _scenarioStorage.GetAllAsync();
        var results = await _scenarioStorage.GetTestResultsAsync();

        if (scenarios.Count == 0)
        {
            Console.WriteLine("❌ No test scenarios found.");
            Console.WriteLine("Create scenarios with: dotnet run -- generate --name <name> --endpoint <url>");
            return;
        }

        var report = _reportGenerator.GenerateReport(scenarios, results);
        var textReport = _reportGenerator.GenerateTextReport(report);

        Console.WriteLine(textReport);

        // Save to file if requested
        var outputFile = ArgumentParser.GetArgValue(args, "--output");
        if (!string.IsNullOrEmpty(outputFile))
        {
            await File.WriteAllTextAsync(outputFile, textReport);
            Console.WriteLine($"💾 Report saved to: {outputFile}");
        }
    }
}

