using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TestAI.Application.DTOs;
using TestAI.Application.UseCases;
using TestAI.Domain.Entities;
using TestAI.Domain.Enums;
using TestAI.Domain.Interfaces;
using TestResult = TestAI.Domain.Entities.TestResult;
using TestAI.Infrastructure.Executors;
using TestAI.Infrastructure.Generators;
using TestAI.Infrastructure.Services;

var builder = Host.CreateApplicationBuilder(args);

// Configuration
builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// Services
builder.Services.AddLogging(configure => configure.AddConsole());
builder.Services.AddHttpClient();

// Register domain services
var groqApiKey = builder.Configuration["Groq:ApiKey"] ?? Environment.GetEnvironmentVariable("GROQ_API_KEY") ?? throw new InvalidOperationException("Groq API key not found. Set it in appsettings.json or GROQ_API_KEY environment variable.");
builder.Services.AddSingleton<IAIService>(sp => 
    new GroqAIService(groqApiKey, sp.GetRequiredService<ILogger<GroqAIService>>()));

builder.Services.AddSingleton<ITestFrameworkGenerator, TestFrameworkGenerator>();

// Register executors
builder.Services.AddScoped<ITestExecutor, RestApiTestExecutor>(sp =>
{
    var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
    var httpClient = httpClientFactory.CreateClient();
    var logger = sp.GetRequiredService<ILogger<RestApiTestExecutor>>();
    return new RestApiTestExecutor(httpClient, logger);
});

builder.Services.AddScoped<ITestExecutor, SoapApiTestExecutor>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<SoapApiTestExecutor>>();
    return new SoapApiTestExecutor(logger);
});

// Register use cases
builder.Services.AddScoped<GenerateTestScenarioUseCase>();
builder.Services.AddScoped<ExecuteTestUseCase>();
builder.Services.AddScoped<AnalyzeTestResultsUseCase>();
builder.Services.AddScoped<UpdateTestScenarioUseCase>();

var host = builder.Build();
var serviceProvider = host.Services;

// Simple CLI
if (args.Length == 0)
{
    Console.WriteLine("TestAI - AI-powered test automation tool");
    Console.WriteLine("\nUsage:");
    Console.WriteLine("  generate --name <name> --endpoint <url> [options]");
    Console.WriteLine("  execute --endpoint <url> [options]");
    Console.WriteLine("  analyze");
    Console.WriteLine("  update --id <guid> --changes <description>");
    return 0;
}

var command = args[0].ToLower();

try
{
    switch (command)
    {
        case "generate":
            await HandleGenerateCommand(args, serviceProvider);
            break;
        case "execute":
            await HandleExecuteCommand(args, serviceProvider);
            break;
        case "analyze":
            await HandleAnalyzeCommand(args, serviceProvider);
            break;
        case "update":
            await HandleUpdateCommand(args, serviceProvider);
            break;
        default:
            Console.WriteLine($"Unknown command: {command}");
            return 1;
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
    return 1;
}

return 0;

static async Task HandleGenerateCommand(string[] args, IServiceProvider sp)
{
    var useCase = sp.GetRequiredService<GenerateTestScenarioUseCase>();
    var name = GetArgValue(args, "--name") ?? throw new ArgumentException("--name is required");
    var endpoint = GetArgValue(args, "--endpoint") ?? throw new ArgumentException("--endpoint is required");
    var apiType = Enum.TryParse<ApiType>(GetArgValue(args, "--api-type") ?? "Rest", out var at) ? at : ApiType.Rest;
    var framework = Enum.TryParse<TestFramework>(GetArgValue(args, "--framework") ?? "xUnit", out var fw) ? fw : TestFramework.xUnit;
    var method = GetArgValue(args, "--method") ?? "GET";
    var body = GetArgValue(args, "--body");
    var description = GetArgValue(args, "--description") ?? string.Empty;

    var request = new GenerateTestScenarioRequest
    {
        Name = name,
        ApiEndpoint = endpoint,
        ApiType = apiType,
        Framework = framework,
        HttpMethod = method,
        RequestBody = body,
        Description = description
    };

    Console.WriteLine($"Generating test scenario: {name}...");
    var response = await useCase.ExecuteAsync(request);
    
    Console.WriteLine($"\nTest scenario generated successfully!");
    Console.WriteLine($"ID: {response.TestScenario.Id}");
    Console.WriteLine($"\nGenerated Code:\n{response.GeneratedCode}");
}

static async Task HandleExecuteCommand(string[] args, IServiceProvider sp)
{
    var useCase = sp.GetRequiredService<ExecuteTestUseCase>();
    var endpoint = GetArgValue(args, "--endpoint") ?? throw new ArgumentException("--endpoint is required");
    var apiType = Enum.TryParse<ApiType>(GetArgValue(args, "--api-type") ?? "Rest", out var at) ? at : ApiType.Rest;
    var method = GetArgValue(args, "--method") ?? "GET";
    var body = GetArgValue(args, "--body");

    var scenario = new TestScenario
    {
        Id = Guid.NewGuid(),
        Name = "Quick Test",
        ApiEndpoint = endpoint,
        ApiType = apiType,
        HttpMethod = method,
        RequestBody = body,
        CreatedAt = DateTime.UtcNow
    };

    Console.WriteLine($"Executing test for endpoint: {endpoint}...");
    var result = await useCase.ExecuteAsync(scenario);
    
    Console.WriteLine($"\nTest execution completed!");
    Console.WriteLine($"Success: {result.IsSuccess}");
    Console.WriteLine($"Status Code: {result.StatusCode}");
    Console.WriteLine($"Execution Time: {result.ExecutionTimeMs}ms");
    
    if (!string.IsNullOrEmpty(result.ErrorMessage))
    {
        Console.WriteLine($"Error: {result.ErrorMessage}");
    }
    
    if (!string.IsNullOrEmpty(result.ResponseBody))
    {
        Console.WriteLine($"\nResponse:\n{result.ResponseBody}");
    }
}

static async Task HandleAnalyzeCommand(string[] args, IServiceProvider sp)
{
    var useCase = sp.GetRequiredService<AnalyzeTestResultsUseCase>();
    var results = new List<TestResult>(); // In production, load from file or database
    
    Console.WriteLine("Analyzing test results...");
    var analysis = await useCase.ExecuteAsync(results);
    
    Console.WriteLine("\nAnalysis Results:");
    Console.WriteLine(analysis);
}

static async Task HandleUpdateCommand(string[] args, IServiceProvider sp)
{
    var useCase = sp.GetRequiredService<UpdateTestScenarioUseCase>();
    var idStr = GetArgValue(args, "--id") ?? throw new ArgumentException("--id is required");
    var changes = GetArgValue(args, "--changes") ?? throw new ArgumentException("--changes is required");
    
    if (!Guid.TryParse(idStr, out var id))
    {
        throw new ArgumentException("Invalid GUID format for --id");
    }

    var scenario = new TestScenario
    {
        Id = id,
        TestCode = "// Existing test code would be loaded here"
    };

    Console.WriteLine($"Updating test scenario: {id}...");
    var updated = await useCase.ExecuteAsync(scenario, changes);
    
    Console.WriteLine($"\nTest scenario updated successfully!");
    Console.WriteLine($"\nUpdated Code:\n{updated.TestCode}");
}

static string? GetArgValue(string[] args, string argName)
{
    for (int i = 0; i < args.Length - 1; i++)
    {
        if (args[i].Equals(argName, StringComparison.OrdinalIgnoreCase))
        {
            return args[i + 1];
        }
    }
    return null;
}
