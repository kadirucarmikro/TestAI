using Microsoft.Extensions.Logging;
using TestAI.Application.DTOs;
using TestAI.Application.Services;
using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;

namespace TestAI.Application.UseCases;

public class GenerateTestScenarioUseCase
{
    private readonly IAIService _aiService;
    private readonly ITestFrameworkGenerator _frameworkGenerator;
    private readonly ILogger<GenerateTestScenarioUseCase> _logger;

    public GenerateTestScenarioUseCase(
        IAIService aiService,
        ITestFrameworkGenerator frameworkGenerator,
        ILogger<GenerateTestScenarioUseCase> logger)
    {
        _aiService = aiService;
        _frameworkGenerator = frameworkGenerator;
        _logger = logger;
    }

    public async Task<GenerateTestScenarioResponse> ExecuteAsync(
        GenerateTestScenarioRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Generating test scenario: {Name}", request.Name);

        var scenario = new TestScenario
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            ApiEndpoint = request.ApiEndpoint,
            ApiType = request.ApiType,
            Framework = request.Framework,
            HttpMethod = request.HttpMethod,
            RequestBody = request.RequestBody,
            Headers = request.Headers,
            ClassName = request.ClassName,
            MethodName = request.MethodName,
            CreatedAt = DateTime.UtcNow
        };

        // Generate prompt using template
        var prompt = PromptTemplates.GenerateTestScenarioPrompt(scenario, request.Framework);

        // Generate test code using AI
        var generatedCode = await _aiService.GenerateTestCodeAsync(prompt, cancellationToken);

        // Update scenario with generated code
        scenario.TestCode = generatedCode;

        _logger.LogInformation("Test scenario generated successfully: {Id}", scenario.Id);

        return new GenerateTestScenarioResponse
        {
            TestScenario = scenario,
            GeneratedCode = generatedCode
        };
    }
}

