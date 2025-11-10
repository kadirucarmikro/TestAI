using System.Text;
using System.Text.Json;
using TestAI.Domain.Entities;
using TestResult = TestAI.Domain.Entities.TestResult;

namespace TestAI.Infrastructure.Reporting;

public class TestResultReporter
{
    public string GenerateJsonReport(IEnumerable<TestResult> results)
    {
        var report = new
        {
            GeneratedAt = DateTime.UtcNow,
            TotalTests = results.Count(),
            PassedTests = results.Count(r => r.IsSuccess),
            FailedTests = results.Count(r => !r.IsSuccess),
            AverageExecutionTime = results.Average(r => r.ExecutionTimeMs),
            Results = results.Select(r => new
            {
                r.Id,
                r.TestScenarioId,
                r.IsSuccess,
                r.StatusCode,
                r.ExecutionTimeMs,
                r.ExecutedAt,
                r.ErrorMessage
            })
        };

        return JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
    }

    public string GenerateHtmlReport(IEnumerable<TestResult> results)
    {
        var sb = new StringBuilder();
        var totalTests = results.Count();
        var passedTests = results.Count(r => r.IsSuccess);
        var failedTests = results.Count(r => !r.IsSuccess);
        var successRate = totalTests > 0 ? (passedTests * 100.0 / totalTests) : 0;

        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html>");
        sb.AppendLine("<head>");
        sb.AppendLine("<title>Test Results Report</title>");
        sb.AppendLine("<style>");
        sb.AppendLine("body { font-family: Arial, sans-serif; margin: 20px; }");
        sb.AppendLine("table { border-collapse: collapse; width: 100%; margin-top: 20px; }");
        sb.AppendLine("th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }");
        sb.AppendLine("th { background-color: #4CAF50; color: white; }");
        sb.AppendLine(".success { background-color: #d4edda; }");
        sb.AppendLine(".failure { background-color: #f8d7da; }");
        sb.AppendLine(".summary { background-color: #e7f3ff; padding: 15px; border-radius: 5px; }");
        sb.AppendLine("</style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        sb.AppendLine("<h1>Test Results Report</h1>");
        sb.AppendLine($"<div class='summary'>");
        sb.AppendLine($"<h2>Summary</h2>");
        sb.AppendLine($"<p><strong>Generated At:</strong> {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC</p>");
        sb.AppendLine($"<p><strong>Total Tests:</strong> {totalTests}</p>");
        sb.AppendLine($"<p><strong>Passed:</strong> {passedTests}</p>");
        sb.AppendLine($"<p><strong>Failed:</strong> {failedTests}</p>");
        sb.AppendLine($"<p><strong>Success Rate:</strong> {successRate:F2}%</p>");
        sb.AppendLine($"<p><strong>Average Execution Time:</strong> {results.Average(r => r.ExecutionTimeMs):F2}ms</p>");
        sb.AppendLine("</div>");

        sb.AppendLine("<h2>Test Results</h2>");
        sb.AppendLine("<table>");
        sb.AppendLine("<tr><th>ID</th><th>Success</th><th>Status Code</th><th>Execution Time (ms)</th><th>Executed At</th><th>Error</th></tr>");

        foreach (var result in results)
        {
            var rowClass = result.IsSuccess ? "success" : "failure";
            sb.AppendLine($"<tr class='{rowClass}'>");
            sb.AppendLine($"<td>{result.Id}</td>");
            sb.AppendLine($"<td>{result.IsSuccess}</td>");
            sb.AppendLine($"<td>{result.StatusCode ?? 0}</td>");
            sb.AppendLine($"<td>{result.ExecutionTimeMs}</td>");
            sb.AppendLine($"<td>{result.ExecutedAt:yyyy-MM-dd HH:mm:ss}</td>");
            sb.AppendLine($"<td>{result.ErrorMessage ?? "-"}</td>");
            sb.AppendLine("</tr>");
        }

        sb.AppendLine("</table>");
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");

        return sb.ToString();
    }

    public void PrintConsoleReport(IEnumerable<TestResult> results)
    {
        var totalTests = results.Count();
        var passedTests = results.Count(r => r.IsSuccess);
        var failedTests = results.Count(r => !r.IsSuccess);
        var successRate = totalTests > 0 ? (passedTests * 100.0 / totalTests) : 0;

        Console.WriteLine("=".PadRight(80, '='));
        Console.WriteLine("TEST RESULTS REPORT");
        Console.WriteLine("=".PadRight(80, '='));
        Console.WriteLine($"Generated At: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC");
        Console.WriteLine($"Total Tests: {totalTests}");
        Console.WriteLine($"Passed: {passedTests}");
        Console.WriteLine($"Failed: {failedTests}");
        Console.WriteLine($"Success Rate: {successRate:F2}%");
        Console.WriteLine($"Average Execution Time: {results.Average(r => r.ExecutionTimeMs):F2}ms");
        Console.WriteLine("=".PadRight(80, '='));
        Console.WriteLine();

        Console.WriteLine("Detailed Results:");
        Console.WriteLine("-".PadRight(80, '-'));
        
        foreach (var result in results)
        {
            var status = result.IsSuccess ? "✓ PASS" : "✗ FAIL";
            var color = result.IsSuccess ? ConsoleColor.Green : ConsoleColor.Red;
            
            Console.ForegroundColor = color;
            Console.Write($"{status} ");
            Console.ResetColor();
            
            Console.WriteLine($"ID: {result.Id}, Status: {result.StatusCode}, Time: {result.ExecutionTimeMs}ms");
            
            if (!string.IsNullOrEmpty(result.ErrorMessage))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"  Error: {result.ErrorMessage}");
                Console.ResetColor();
            }
        }
        
        Console.WriteLine("-".PadRight(80, '-'));
    }
}

