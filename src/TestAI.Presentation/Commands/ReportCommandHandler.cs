using TestAI.Domain.Interfaces;
using TestAI.Infrastructure.Reports;
using TestAI.Presentation.Helpers;
using DomainTestResult = TestAI.Domain.Entities.TestResult;

namespace TestAI.Presentation.Commands;

public class ReportCommandHandler : ICommandHandler
{
    private readonly ITestScenarioRepository _storage;
    private readonly HtmlReportGenerator _htmlGenerator;

    public ReportCommandHandler(ITestScenarioRepository storage)
    {
        _storage = storage;
        _htmlGenerator = new HtmlReportGenerator();
    }

    public async Task ExecuteAsync(string[] args)
    {
        var format = ArgumentParser.GetArgValue(args, "--format") ?? "html";
        var output = ArgumentParser.GetArgValue(args, "--output") ?? "test-report.html";
        var scenarioIdStr = ArgumentParser.GetArgValue(args, "--scenario-id");

        List<DomainTestResult> results;

        if (!string.IsNullOrEmpty(scenarioIdStr))
        {
            if (!Guid.TryParse(scenarioIdStr, out var scenarioId))
            {
                Console.WriteLine("❌ Invalid GUID format for --scenario-id");
                return;
            }
            results = await _storage.GetTestResultsAsync(scenarioId);
        }
        else
        {
            results = await _storage.GetTestResultsAsync();
        }

        if (results.Count == 0)
        {
            Console.WriteLine("❌ No test results found.");
            Console.WriteLine("Run some tests first with: dotnet run -- run --id <scenario-id>");
            return;
        }

        if (format.ToLower() == "html")
        {
            var title = ArgumentParser.GetArgValue(args, "--title") ?? "Test Execution Report";
            var html = _htmlGenerator.GenerateReport(results, title);
            await File.WriteAllTextAsync(output, html);
            Console.WriteLine($"✅ HTML report generated: {output}");
            Console.WriteLine($"📊 Total tests: {results.Count}");
            Console.WriteLine($"✅ Passed: {results.Count(r => r.IsSuccess)}");
            Console.WriteLine($"❌ Failed: {results.Count(r => !r.IsSuccess)}");
            Console.WriteLine($"\n💡 Open in browser: file://{Path.GetFullPath(output)}");
        }
        else
        {
            Console.WriteLine($"❌ Unsupported format: {format}");
            Console.WriteLine("Supported formats: html");
        }
    }
}

