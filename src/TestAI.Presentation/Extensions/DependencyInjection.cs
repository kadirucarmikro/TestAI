using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TestAI.Application.UseCases;
using TestAI.Domain.Interfaces;
using TestAI.Infrastructure.Executors;
using TestAI.Infrastructure.Generators;
using TestAI.Infrastructure.Services;
using TestAI.Infrastructure.Storage;
using TestAI.Presentation.Commands;
using TestAI.Presentation.Routing;

namespace TestAI.Presentation.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Logging
        services.AddLogging(configure => configure.AddConsole());
        
        // HTTP Client
        services.AddHttpClient();

        // Register domain services
        var groqApiKey = configuration["Groq:ApiKey"] 
            ?? Environment.GetEnvironmentVariable("GROQ_API_KEY") 
            ?? throw new InvalidOperationException("Groq API key not found. Set it in appsettings.json or GROQ_API_KEY environment variable.");
        
        services.AddSingleton<IAIService>(sp => 
            new GroqAIService(groqApiKey, sp.GetRequiredService<ILogger<GroqAIService>>()));

        services.AddSingleton<ITestFrameworkGenerator, TestFrameworkGenerator>();

        // Register executors
        services.AddScoped<ITestExecutor, RestApiTestExecutor>(sp =>
        {
            var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
            var httpClient = httpClientFactory.CreateClient();
            var logger = sp.GetRequiredService<ILogger<RestApiTestExecutor>>();
            return new RestApiTestExecutor(httpClient, logger);
        });

        services.AddScoped<ITestExecutor, SoapApiTestExecutor>(sp =>
        {
            var logger = sp.GetRequiredService<ILogger<SoapApiTestExecutor>>();
            return new SoapApiTestExecutor(logger);
        });

        // Register use cases
        services.AddScoped<GenerateTestScenarioUseCase>();
        services.AddScoped<ExecuteTestUseCase>();
        services.AddScoped<AnalyzeTestResultsUseCase>();
        services.AddScoped<UpdateTestScenarioUseCase>();

        // Register storage
        services.AddSingleton<ITestScenarioRepository, TestScenarioRepository>();
        services.AddSingleton<TestAI.Infrastructure.Storage.TestSuiteRepository>();
        services.AddSingleton<TestAI.Infrastructure.Storage.TestScenarioVersionRepository>();

        // Register command handlers
        services.AddScoped<GenerateCommandHandler>();
        services.AddScoped<ListCommandHandler>();
        services.AddScoped<SearchCommandHandler>();
        services.AddScoped<ShowCommandHandler>();
        services.AddScoped<RunCommandHandler>();
        services.AddScoped<RunAllCommandHandler>();
        services.AddScoped<RunBatchCommandHandler>();
        services.AddScoped<ExecuteCommandHandler>();
        services.AddScoped<DeleteCommandHandler>();
        services.AddScoped<ExportCommandHandler>();
        services.AddScoped<ImportCommandHandler>();
        services.AddScoped<ResultsCommandHandler>();
        services.AddScoped<AnalyzeCommandHandler>();
        services.AddScoped<UpdateCommandHandler>();
        
        // Register suite command handlers
        services.AddScoped<SuiteCommandHandler>();
        services.AddScoped<SuiteCreateCommandHandler>();
        services.AddScoped<SuiteAddCommandHandler>();
        services.AddScoped<SuiteRunCommandHandler>();
        services.AddScoped<SuiteListCommandHandler>();
        services.AddScoped<SuiteShowCommandHandler>();
        services.AddScoped<SuiteDeleteCommandHandler>();
        services.AddScoped<ReportCommandHandler>();
        services.AddScoped<CopyCommandHandler>();
        services.AddScoped<EnvCommandHandler>();
        services.AddScoped<TemplateCommandHandler>();
        services.AddScoped<VersionCommandHandler>();
        services.AddScoped<CoverageCommandHandler>();

        // Register command router
        services.AddScoped<CommandRouter>();

        return services;
    }
}

