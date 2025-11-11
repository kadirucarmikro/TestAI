using TestAI.Domain.Entities;
using DomainTestResult = TestAI.Domain.Entities.TestResult;

namespace TestAI.Infrastructure.Reports;

public class CoverageReportGenerator
{
    public CoverageReport GenerateReport(
        List<TestScenario> scenarios,
        List<DomainTestResult> results)
    {
        var report = new CoverageReport
        {
            GeneratedAt = DateTime.UtcNow,
            TotalScenarios = scenarios.Count,
            TestedScenarios = new HashSet<Guid>(),
            UntestedScenarios = new List<TestScenario>(),
            SuccessRate = 0,
            AverageExecutionTime = 0,
            StatusCodeDistribution = new Dictionary<int, int>(),
            FrameworkDistribution = new Dictionary<string, int>(),
            ApiTypeDistribution = new Dictionary<string, int>()
        };

        // Analyze results
        foreach (var result in results)
        {
            report.TestedScenarios.Add(result.TestScenarioId);
        }

        // Find untested scenarios
        foreach (var scenario in scenarios)
        {
            if (!report.TestedScenarios.Contains(scenario.Id))
            {
                report.UntestedScenarios.Add(scenario);
            }
        }

        // Calculate success rate
        if (results.Count > 0)
        {
            var successfulResults = results.Count(r => r.IsSuccess);
            report.SuccessRate = (successfulResults * 100.0) / results.Count;
            report.AverageExecutionTime = results.Where(r => r.ExecutionTimeMs > 0).Any()
                ? results.Where(r => r.ExecutionTimeMs > 0).Average(r => r.ExecutionTimeMs)
                : 0;
        }

        // Status code distribution
        foreach (var result in results.Where(r => r.StatusCode.HasValue))
        {
            var code = result.StatusCode!.Value;
            report.StatusCodeDistribution[code] = report.StatusCodeDistribution.GetValueOrDefault(code, 0) + 1;
        }

        // Framework distribution
        foreach (var scenario in scenarios)
        {
            var framework = scenario.Framework.ToString();
            report.FrameworkDistribution[framework] = report.FrameworkDistribution.GetValueOrDefault(framework, 0) + 1;
        }

        // API type distribution
        foreach (var scenario in scenarios)
        {
            var apiType = scenario.ApiType.ToString();
            report.ApiTypeDistribution[apiType] = report.ApiTypeDistribution.GetValueOrDefault(apiType, 0) + 1;
        }

        // Calculate coverage percentage
        report.CoveragePercentage = scenarios.Count > 0
            ? (report.TestedScenarios.Count * 100.0) / scenarios.Count
            : 0;

        return report;
    }

    public string GenerateTextReport(CoverageReport report)
    {
        var output = new System.Text.StringBuilder();
        
        output.AppendLine("═══════════════════════════════════════════════════════════════════════════════");
        output.AppendLine("                    TEST COVERAGE REPORT");
        output.AppendLine("═══════════════════════════════════════════════════════════════════════════════");
        output.AppendLine($"Generated: {report.GeneratedAt:yyyy-MM-dd HH:mm:ss UTC}");
        output.AppendLine();

        // Summary
        output.AppendLine("📊 SUMMARY");
        output.AppendLine("─────────────────────────────────────────────────────────────────────────────────");
        output.AppendLine($"Total Scenarios:        {report.TotalScenarios}");
        output.AppendLine($"Tested Scenarios:       {report.TestedScenarios.Count}");
        output.AppendLine($"Untested Scenarios:     {report.UntestedScenarios.Count}");
        output.AppendLine($"Coverage:               {report.CoveragePercentage:F1}%");
        output.AppendLine($"Success Rate:           {report.SuccessRate:F1}%");
        output.AppendLine($"Avg Execution Time:     {report.AverageExecutionTime:F0}ms");
        output.AppendLine();

        // Status Code Distribution
        if (report.StatusCodeDistribution.Any())
        {
            output.AppendLine("📈 STATUS CODE DISTRIBUTION");
            output.AppendLine("─────────────────────────────────────────────────────────────────────────────────");
            foreach (var kvp in report.StatusCodeDistribution.OrderBy(k => k.Key))
            {
                var statusBar = new string('█', Math.Min(50, kvp.Value));
                output.AppendLine($"{kvp.Key,-6} {statusBar} {kvp.Value}");
            }
            output.AppendLine();
        }

        // Framework Distribution
        if (report.FrameworkDistribution.Any())
        {
            output.AppendLine("🔧 FRAMEWORK DISTRIBUTION");
            output.AppendLine("─────────────────────────────────────────────────────────────────────────────────");
            foreach (var kvp in report.FrameworkDistribution.OrderByDescending(k => k.Value))
            {
                var percentage = report.TotalScenarios > 0 
                    ? (kvp.Value * 100.0) / report.TotalScenarios 
                    : 0;
                output.AppendLine($"{kvp.Key,-15} {kvp.Value,3} scenarios ({percentage:F1}%)");
            }
            output.AppendLine();
        }

        // API Type Distribution
        if (report.ApiTypeDistribution.Any())
        {
            output.AppendLine("🌐 API TYPE DISTRIBUTION");
            output.AppendLine("─────────────────────────────────────────────────────────────────────────────────");
            foreach (var kvp in report.ApiTypeDistribution.OrderByDescending(k => k.Value))
            {
                var percentage = report.TotalScenarios > 0 
                    ? (kvp.Value * 100.0) / report.TotalScenarios 
                    : 0;
                output.AppendLine($"{kvp.Key,-15} {kvp.Value,3} scenarios ({percentage:F1}%)");
            }
            output.AppendLine();
        }

        // Untested Scenarios
        if (report.UntestedScenarios.Any())
        {
            output.AppendLine("⚠️  UNTESTED SCENARIOS");
            output.AppendLine("─────────────────────────────────────────────────────────────────────────────────");
            foreach (var scenario in report.UntestedScenarios.Take(10))
            {
                output.AppendLine($"  • {scenario.Name} ({scenario.Id})");
            }
            if (report.UntestedScenarios.Count > 10)
            {
                output.AppendLine($"  ... and {report.UntestedScenarios.Count - 10} more");
            }
            output.AppendLine();
        }

        // Coverage Bar
        output.AppendLine("📊 COVERAGE VISUALIZATION");
        output.AppendLine("─────────────────────────────────────────────────────────────────────────────────");
        var coverageBarLength = 50;
        var filledLength = (int)(report.CoveragePercentage / 100.0 * coverageBarLength);
        var coverageBar = new string('█', filledLength) + new string('░', coverageBarLength - filledLength);
        var color = report.CoveragePercentage >= 80 ? "✅" : report.CoveragePercentage >= 50 ? "⚠️" : "❌";
        output.AppendLine($"{color} [{coverageBar}] {report.CoveragePercentage:F1}%");
        output.AppendLine();

        return output.ToString();
    }
}

public class CoverageReport
{
    public DateTime GeneratedAt { get; set; }
    public int TotalScenarios { get; set; }
    public HashSet<Guid> TestedScenarios { get; set; } = new();
    public List<TestScenario> UntestedScenarios { get; set; } = new();
    public double CoveragePercentage { get; set; }
    public double SuccessRate { get; set; }
    public double AverageExecutionTime { get; set; }
    public Dictionary<int, int> StatusCodeDistribution { get; set; } = new();
    public Dictionary<string, int> FrameworkDistribution { get; set; } = new();
    public Dictionary<string, int> ApiTypeDistribution { get; set; } = new();
}

