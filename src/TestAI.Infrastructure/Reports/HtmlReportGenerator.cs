using System.Text;
using TestAI.Domain.Entities;
using DomainTestResult = TestAI.Domain.Entities.TestResult;

namespace TestAI.Infrastructure.Reports;

public class HtmlReportGenerator
{
    public string GenerateReport(List<DomainTestResult> results, string? title = null)
    {
        var html = new StringBuilder();
        var reportTitle = title ?? "Test Execution Report";
        var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC");
        
        var totalTests = results.Count;
        var passedTests = results.Count(r => r.IsSuccess);
        var failedTests = results.Count(r => !r.IsSuccess);
        var successRate = totalTests > 0 ? (passedTests * 100.0 / totalTests) : 0;
        var avgExecutionTime = totalTests > 0 ? results.Average(r => r.ExecutionTimeMs) : 0;

        html.AppendLine("<!DOCTYPE html>");
        html.AppendLine("<html lang='en'>");
        html.AppendLine("<head>");
        html.AppendLine("    <meta charset='UTF-8'>");
        html.AppendLine("    <meta name='viewport' content='width=device-width, initial-scale=1.0'>");
        html.AppendLine($"    <title>{reportTitle}</title>");
        html.AppendLine("    <style>");
        html.AppendLine(GetStyles());
        html.AppendLine("    </style>");
        html.AppendLine("</head>");
        html.AppendLine("<body>");
        html.AppendLine("    <div class='container'>");
        html.AppendLine($"        <h1>{reportTitle}</h1>");
        html.AppendLine($"        <p class='timestamp'>Generated: {timestamp}</p>");
        
        // Summary Section
        html.AppendLine("        <div class='summary'>");
        html.AppendLine("            <div class='summary-card total'>");
        html.AppendLine($"                <div class='summary-value'>{totalTests}</div>");
        html.AppendLine("                <div class='summary-label'>Total Tests</div>");
        html.AppendLine("            </div>");
        html.AppendLine("            <div class='summary-card passed'>");
        html.AppendLine($"                <div class='summary-value'>{passedTests}</div>");
        html.AppendLine("                <div class='summary-label'>Passed</div>");
        html.AppendLine("            </div>");
        html.AppendLine("            <div class='summary-card failed'>");
        html.AppendLine($"                <div class='summary-value'>{failedTests}</div>");
        html.AppendLine("                <div class='summary-label'>Failed</div>");
        html.AppendLine("            </div>");
        html.AppendLine("            <div class='summary-card rate'>");
        html.AppendLine($"                <div class='summary-value'>{successRate:F1}%</div>");
        html.AppendLine("                <div class='summary-label'>Success Rate</div>");
        html.AppendLine("            </div>");
        html.AppendLine("            <div class='summary-card time'>");
        html.AppendLine($"                <div class='summary-value'>{avgExecutionTime:F0}ms</div>");
        html.AppendLine("                <div class='summary-label'>Avg Time</div>");
        html.AppendLine("            </div>");
        html.AppendLine("        </div>");

        // Results Table
        html.AppendLine("        <h2>Test Results</h2>");
        html.AppendLine("        <table class='results-table'>");
        html.AppendLine("            <thead>");
        html.AppendLine("                <tr>");
        html.AppendLine("                    <th>Status</th>");
        html.AppendLine("                    <th>Scenario ID</th>");
        html.AppendLine("                    <th>Status Code</th>");
        html.AppendLine("                    <th>Execution Time</th>");
        html.AppendLine("                    <th>Executed At</th>");
        html.AppendLine("                </tr>");
        html.AppendLine("            </thead>");
        html.AppendLine("            <tbody>");

        foreach (var result in results.OrderByDescending(r => r.ExecutedAt))
        {
            var statusClass = result.IsSuccess ? "status-pass" : "status-fail";
            var statusIcon = result.IsSuccess ? "✅" : "❌";
            var statusText = result.IsSuccess ? "PASS" : "FAIL";
            var executedDate = result.ExecutedAt == DateTime.MinValue 
                ? "N/A" 
                : result.ExecutedAt.ToString("yyyy-MM-dd HH:mm:ss");

            html.AppendLine("                <tr>");
            html.AppendLine($"                    <td class='{statusClass}'><span class='status-icon'>{statusIcon}</span> {statusText}</td>");
            html.AppendLine($"                    <td class='monospace'>{result.TestScenarioId}</td>");
            html.AppendLine($"                    <td>{result.StatusCode ?? 0}</td>");
            html.AppendLine($"                    <td>{result.ExecutionTimeMs}ms</td>");
            html.AppendLine($"                    <td>{executedDate}</td>");
            html.AppendLine("                </tr>");

            if (!result.IsSuccess && !string.IsNullOrEmpty(result.ErrorMessage))
            {
                html.AppendLine("                <tr class='error-detail'>");
                html.AppendLine($"                    <td colspan='5'><strong>Error:</strong> {EscapeHtml(result.ErrorMessage)}</td>");
                html.AppendLine("                </tr>");
            }
        }

        html.AppendLine("            </tbody>");
        html.AppendLine("        </table>");
        html.AppendLine("    </div>");
        html.AppendLine("</body>");
        html.AppendLine("</html>");

        return html.ToString();
    }

    private string GetStyles()
    {
        return @"
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }
        body {
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Oxygen, Ubuntu, Cantarell, sans-serif;
            background: #f5f5f5;
            padding: 20px;
            color: #333;
        }
        .container {
            max-width: 1200px;
            margin: 0 auto;
            background: white;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }
        h1 {
            color: #2c3e50;
            margin-bottom: 10px;
        }
        .timestamp {
            color: #7f8c8d;
            margin-bottom: 30px;
        }
        .summary {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));
            gap: 20px;
            margin-bottom: 40px;
        }
        .summary-card {
            background: #f8f9fa;
            padding: 20px;
            border-radius: 8px;
            text-align: center;
            border-left: 4px solid #3498db;
        }
        .summary-card.passed {
            border-left-color: #27ae60;
        }
        .summary-card.failed {
            border-left-color: #e74c3c;
        }
        .summary-card.rate {
            border-left-color: #9b59b6;
        }
        .summary-card.time {
            border-left-color: #f39c12;
        }
        .summary-value {
            font-size: 32px;
            font-weight: bold;
            color: #2c3e50;
            margin-bottom: 5px;
        }
        .summary-label {
            font-size: 14px;
            color: #7f8c8d;
            text-transform: uppercase;
        }
        h2 {
            color: #2c3e50;
            margin: 30px 0 15px 0;
        }
        .results-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }
        .results-table th {
            background: #34495e;
            color: white;
            padding: 12px;
            text-align: left;
            font-weight: 600;
        }
        .results-table td {
            padding: 12px;
            border-bottom: 1px solid #ecf0f1;
        }
        .results-table tr:hover {
            background: #f8f9fa;
        }
        .status-pass {
            color: #27ae60;
            font-weight: 600;
        }
        .status-fail {
            color: #e74c3c;
            font-weight: 600;
        }
        .status-icon {
            margin-right: 5px;
        }
        .monospace {
            font-family: 'Courier New', monospace;
            font-size: 12px;
        }
        .error-detail {
            background: #fee;
        }
        .error-detail td {
            padding-left: 30px;
            color: #c0392b;
        }
        ";
    }

    private string EscapeHtml(string text)
    {
        return text
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("'", "&#39;");
    }
}

