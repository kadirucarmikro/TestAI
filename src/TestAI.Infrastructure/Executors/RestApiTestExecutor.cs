using System.Diagnostics;
using System.Net.Http.Json;
using System.Text;
using Microsoft.Extensions.Logging;
using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;
using TestResult = TestAI.Domain.Entities.TestResult;

namespace TestAI.Infrastructure.Executors;

public class RestApiTestExecutor : ITestExecutor
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<RestApiTestExecutor> _logger;

    public RestApiTestExecutor(HttpClient httpClient, ILogger<RestApiTestExecutor> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<TestResult> ExecuteAsync(TestScenario scenario, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        var result = new TestResult
        {
            Id = Guid.NewGuid(),
            TestScenarioId = scenario.Id,
            ExecutedAt = DateTime.UtcNow
        };

        try
        {
            _logger.LogInformation("Executing REST API test for endpoint: {Endpoint}", scenario.ApiEndpoint);

            var request = CreateHttpRequest(scenario);
            
            var response = await _httpClient.SendAsync(request, cancellationToken);
            stopwatch.Stop();

            result.StatusCode = (int)response.StatusCode;
            result.IsSuccess = response.IsSuccessStatusCode;
            result.ExecutionTimeMs = stopwatch.ElapsedMilliseconds;

            if (response.Content != null)
            {
                result.ResponseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            }

            result.ResponseHeaders = response.Headers.ToDictionary(
                h => h.Key,
                h => string.Join(", ", h.Value));

            if (!result.IsSuccess)
            {
                result.ErrorMessage = $"HTTP {result.StatusCode}: {response.ReasonPhrase}";
            }

            _logger.LogInformation("REST API test completed. Success: {Success}, Status: {Status}", 
                result.IsSuccess, result.StatusCode);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            result.IsSuccess = false;
            result.ErrorMessage = ex.Message;
            result.StackTrace = ex.StackTrace;
            result.ExecutionTimeMs = stopwatch.ElapsedMilliseconds;
            
            _logger.LogError(ex, "Error executing REST API test");
        }

        return result;
    }

    private HttpRequestMessage CreateHttpRequest(TestScenario scenario)
    {
        var method = new HttpMethod(scenario.HttpMethod.ToUpper());
        var request = new HttpRequestMessage(method, scenario.ApiEndpoint);

        // Add headers
        if (scenario.Headers != null)
        {
            foreach (var header in scenario.Headers)
            {
                try
                {
                    request.Headers.Add(header.Key, header.Value);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to add header {Key}", header.Key);
                }
            }
        }

        // Add request body for POST, PUT, PATCH
        if (!string.IsNullOrEmpty(scenario.RequestBody) && 
            (method == HttpMethod.Post || method == HttpMethod.Put || method == new HttpMethod("PATCH")))
        {
            request.Content = new StringContent(scenario.RequestBody, Encoding.UTF8, "application/json");
        }

        return request;
    }
}

