using Microsoft.Extensions.Logging;
using TestAI.Application.Services;
using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;

namespace TestAI.Application.UseCases;

public class AnalyzeTestResultsUseCase
{
    private readonly IAIService _aiService;
    private readonly ILogger<AnalyzeTestResultsUseCase> _logger;

    public AnalyzeTestResultsUseCase(IAIService aiService, ILogger<AnalyzeTestResultsUseCase> logger)
    {
        _aiService = aiService;
        _logger = logger;
    }

    public async Task<string> ExecuteAsync(
        IEnumerable<TestResult> results,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Analyzing {Count} test results", results.Count());

        var prompt = PromptTemplates.AnalyzeTestResultsPrompt(results);
        var analysis = await _aiService.AnalyzeTestResultsAsync(prompt, cancellationToken);

        _logger.LogInformation("Test results analysis completed");

        return analysis;
    }
}

