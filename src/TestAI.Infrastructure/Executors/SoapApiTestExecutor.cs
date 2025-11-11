using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Xml;
using Microsoft.Extensions.Logging;
using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;
using TestAI.Infrastructure.Helpers;
using TestResult = TestAI.Domain.Entities.TestResult;

namespace TestAI.Infrastructure.Executors;

public class SoapApiTestExecutor : ITestExecutor
{
    private readonly ILogger<SoapApiTestExecutor> _logger;

    public SoapApiTestExecutor(ILogger<SoapApiTestExecutor> logger)
    {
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
            // Resolve environment variables
            var resolvedEndpoint = EnvironmentVariableResolver.Resolve(scenario.ApiEndpoint);
            var resolvedRequestBody = EnvironmentVariableResolver.Resolve(scenario.RequestBody ?? string.Empty);
            
            var resolvedScenario = scenario;
            if (resolvedEndpoint != scenario.ApiEndpoint || resolvedRequestBody != (scenario.RequestBody ?? string.Empty))
            {
                resolvedScenario = new TestScenario
                {
                    Id = scenario.Id,
                    Name = scenario.Name,
                    Description = scenario.Description,
                    TestCode = scenario.TestCode,
                    Framework = scenario.Framework,
                    ApiType = scenario.ApiType,
                    ApiEndpoint = resolvedEndpoint,
                    HttpMethod = scenario.HttpMethod,
                    RequestBody = resolvedRequestBody,
                    Headers = scenario.Headers,
                    CreatedAt = scenario.CreatedAt,
                    UpdatedAt = scenario.UpdatedAt,
                    ClassName = scenario.ClassName,
                    MethodName = scenario.MethodName
                };
            }

            _logger.LogInformation("Executing SOAP API test for endpoint: {Endpoint}", resolvedScenario.ApiEndpoint);

            var soapEnvelope = CreateSoapEnvelope(resolvedScenario);
            var response = await SendSoapRequestAsync(scenario, soapEnvelope, cancellationToken);
            
            stopwatch.Stop();
            result.ExecutionTimeMs = stopwatch.ElapsedMilliseconds;
            result.ResponseBody = response;
            result.IsSuccess = !string.IsNullOrEmpty(response) && !response.Contains("faultstring");

            if (!result.IsSuccess)
            {
                result.ErrorMessage = "SOAP request failed or returned fault";
            }

            _logger.LogInformation("SOAP API test completed. Success: {Success}", result.IsSuccess);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            result.IsSuccess = false;
            result.ErrorMessage = ex.Message;
            result.StackTrace = ex.StackTrace;
            result.ExecutionTimeMs = stopwatch.ElapsedMilliseconds;
            
            _logger.LogError(ex, "Error executing SOAP API test");
        }

        return result;
    }

    private string CreateSoapEnvelope(TestScenario scenario)
    {
        var soapBody = string.IsNullOrEmpty(scenario.RequestBody) 
            ? "<soap:Body></soap:Body>" 
            : $"<soap:Body>{scenario.RequestBody}</soap:Body>";

        return $@"<?xml version=""1.0"" encoding=""utf-8""?>
<soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
    <soap:Header>
    </soap:Header>
    {soapBody}
</soap:Envelope>";
    }

    private async Task<string> SendSoapRequestAsync(TestScenario scenario, string soapEnvelope, CancellationToken cancellationToken)
    {
        using var httpClient = new HttpClient();
        
        var request = new HttpRequestMessage(HttpMethod.Post, scenario.ApiEndpoint)
        {
            Content = new StringContent(soapEnvelope, Encoding.UTF8, "text/xml")
        };

        request.Headers.Add("SOAPAction", scenario.MethodName ?? "");

        if (scenario.Headers != null)
        {
            foreach (var header in scenario.Headers)
            {
                try
                {
                    request.Headers.Add(header.Key, header.Value);
                }
                catch
                {
                    // Ignore header errors
                }
            }
        }

        var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(cancellationToken);
    }
}

