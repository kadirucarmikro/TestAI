using TestAI.Domain.Entities;
using TestAI.Domain.Enums;

namespace TestAI.Application.Services;

public static class PromptTemplates
{
    public static string GenerateTestScenarioPrompt(TestScenario scenario, TestFramework framework)
    {
        var frameworkName = framework.ToString();
        var apiType = scenario.ApiType == ApiType.Rest ? "REST API" : "SOAP/ASMX";
        
        return $@"Generate a complete C# test class using {frameworkName} framework for testing a {apiType} endpoint.

API Details:
- Endpoint: {scenario.ApiEndpoint}
- HTTP Method: {scenario.HttpMethod}
- API Type: {apiType}
{(scenario.RequestBody != null ? $"- Request Body: {scenario.RequestBody}" : "")}
{(scenario.Headers != null && scenario.Headers.Any() ? $"- Headers: {string.Join(", ", scenario.Headers.Select(h => $"{h.Key}={h.Value}"))}" : "")}

Requirements:
1. Create a complete test class with proper namespace
2. Use {frameworkName} attributes and assertions
3. Test both success and failure scenarios
4. Include proper setup and teardown if needed
5. Add meaningful test method names
6. Include assertions for response status, body, and headers
7. Handle exceptions appropriately
8. Use HttpClient or appropriate client for {apiType} calls

Generate only the C# test code, no explanations or markdown formatting.";
    }

    public static string UpdateTestScenarioPrompt(string existingCode, string changes)
    {
        return $@"Update the following C# test code based on the requested changes.

Requested Changes:
{changes}

Current Test Code:
{existingCode}

Requirements:
1. Maintain the existing test framework (xUnit, NUnit, or MSTest)
2. Preserve all working functionality
3. Apply the requested changes
4. Keep code quality and best practices
5. Ensure all tests remain valid

Generate only the updated C# test code, no explanations or markdown formatting.";
    }

    public static string AnalyzeTestResultsPrompt(IEnumerable<TestResult> results)
    {
        var resultsSummary = string.Join("\n", results.Select((r, i) => 
            $@"Test {i + 1}:
- Success: {r.IsSuccess}
- Status Code: {r.StatusCode}
- Execution Time: {r.ExecutionTimeMs}ms
- Error: {r.ErrorMessage ?? "None"}
- Executed At: {r.ExecutedAt}"));

        return $@"Analyze the following test execution results and provide a comprehensive analysis.

Test Results:
{resultsSummary}

Provide analysis covering:
1. Overall success rate and statistics
2. Performance analysis (execution times, bottlenecks)
3. Common failure patterns
4. Error categorization
5. Recommendations for improvement
6. Potential issues and their solutions
7. Best practices suggestions

Format the analysis in a clear, structured manner.";
    }
}

