using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using TestAI.Domain.Interfaces;

namespace TestAI.Infrastructure.Services;

public class GroqAIService : IAIService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<GroqAIService> _logger;
    private const string GroqApiBaseUrl = "https://api.groq.com/openai/v1";
    private const string DefaultModel = "llama-3.1-8b-instant"; // Updated to a more reliable model
    private readonly string _apiKey;

    public GroqAIService(string apiKey, ILogger<GroqAIService> logger, HttpClient? httpClient = null)
    {
        _apiKey = apiKey;
        _logger = logger;
        _httpClient = httpClient ?? new HttpClient();
        // Ensure BaseAddress ends with / for proper URL combination
        _httpClient.BaseAddress = new Uri(GroqApiBaseUrl.TrimEnd('/') + "/");
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
        // PostAsJsonAsync automatically adds Content-Type, so we don't need to add it manually
    }

    public async Task<string> GenerateTestCodeAsync(string prompt, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Generating test code with Groq AI");
            
            var requestBody = new
            {
                model = DefaultModel,
                messages = new[]
                {
                    new { role = "system", content = "You are an expert C# test code generator. Generate clean, well-structured test code following best practices." },
                    new { role = "user", content = prompt }
                },
                temperature = 0.3,
                max_tokens = 4000
            };

            var response = await _httpClient.PostAsJsonAsync("chat/completions", requestBody, cancellationToken);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogError("Groq API error: Status {StatusCode}, Response: {ErrorContent}", 
                    response.StatusCode, errorContent);
                throw new HttpRequestException(
                    $"Groq API returned {response.StatusCode}: {errorContent}");
            }

            var result = await response.Content.ReadFromJsonAsync<GroqChatCompletionResponse>(cancellationToken: cancellationToken);
            
            if (result?.Choices?.Any() == true)
            {
                var generatedCode = result.Choices.First().Message?.Content ?? string.Empty;
                _logger.LogInformation("Test code generated successfully");
                return generatedCode;
            }

            throw new Exception("Failed to generate test code: No response from API");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating test code");
            throw;
        }
    }

    public async Task<string> AnalyzeTestResultsAsync(string testResults, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Analyzing test results with Groq AI");
            
            var prompt = $@"Analyze the following test results and provide insights:
- Success rate
- Common failure patterns
- Performance issues
- Recommendations for improvement

Test Results:
{testResults}";

            var requestBody = new
            {
                model = DefaultModel,
                messages = new[]
                {
                    new { role = "system", content = "You are an expert test analyst. Analyze test results and provide actionable insights." },
                    new { role = "user", content = prompt }
                },
                temperature = 0.2,
                max_tokens = 2000
            };

            var response = await _httpClient.PostAsJsonAsync("chat/completions", requestBody, cancellationToken);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogError("Groq API error: Status {StatusCode}, Response: {ErrorContent}", 
                    response.StatusCode, errorContent);
                throw new HttpRequestException(
                    $"Groq API returned {response.StatusCode}: {errorContent}");
            }

            var result = await response.Content.ReadFromJsonAsync<GroqChatCompletionResponse>(cancellationToken: cancellationToken);
            
            if (result?.Choices?.Any() == true)
            {
                var analysis = result.Choices.First().Message?.Content ?? string.Empty;
                _logger.LogInformation("Test results analyzed successfully");
                return analysis;
            }

            throw new Exception("Failed to analyze test results: No response from API");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error analyzing test results");
            throw;
        }
    }

    public async Task<string> UpdateTestCodeAsync(string existingCode, string changes, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Updating test code with Groq AI");
            
            var prompt = $@"Update the following test code based on these changes:
{changes}

Current Test Code:
{existingCode}

Provide the updated test code that incorporates the changes while maintaining code quality and best practices.";

            var requestBody = new
            {
                model = DefaultModel,
                messages = new[]
                {
                    new { role = "system", content = "You are an expert C# test code refactoring assistant. Update test code while maintaining quality and best practices." },
                    new { role = "user", content = prompt }
                },
                temperature = 0.3,
                max_tokens = 4000
            };

            var response = await _httpClient.PostAsJsonAsync("chat/completions", requestBody, cancellationToken);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogError("Groq API error: Status {StatusCode}, Response: {ErrorContent}", 
                    response.StatusCode, errorContent);
                throw new HttpRequestException(
                    $"Groq API returned {response.StatusCode}: {errorContent}");
            }

            var result = await response.Content.ReadFromJsonAsync<GroqChatCompletionResponse>(cancellationToken: cancellationToken);
            
            if (result?.Choices?.Any() == true)
            {
                var updatedCode = result.Choices.First().Message?.Content ?? string.Empty;
                _logger.LogInformation("Test code updated successfully");
                return updatedCode;
            }

            throw new Exception("Failed to update test code: No response from API");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating test code");
            throw;
        }
    }
}

internal class GroqChatCompletionResponse
{
    public List<GroqChoice>? Choices { get; set; }
}

internal class GroqChoice
{
    public GroqMessage? Message { get; set; }
}

internal class GroqMessage
{
    public string? Content { get; set; }
}

