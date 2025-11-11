using Microsoft.Extensions.DependencyInjection;
using TestAI.Application.UseCases;
using TestAI.Domain.Entities;
using TestAI.Domain.Enums;
using TestAI.Domain.Interfaces;
using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class ExecuteCommandHandler : ICommandHandler
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ITestScenarioRepository _storage;

    public ExecuteCommandHandler(IServiceProvider serviceProvider, ITestScenarioRepository storage)
    {
        _serviceProvider = serviceProvider;
        _storage = storage;
    }

    public async Task ExecuteAsync(string[] args)
    {
        var useCase = _serviceProvider.GetRequiredService<ExecuteTestUseCase>();
        var endpoint = ArgumentParser.GetArgValue(args, "--endpoint") ?? throw new ArgumentException("--endpoint is required");
        var apiType = Enum.TryParse<ApiType>(ArgumentParser.GetArgValue(args, "--api-type") ?? "Rest", out var at) ? at : ApiType.Rest;
        var method = ArgumentParser.GetArgValue(args, "--method") ?? "GET";
        var body = ArgumentParser.GetArgValue(args, "--body");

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

        Console.WriteLine($"🚀 Executing quick test for endpoint: {endpoint}...");
        var result = await useCase.ExecuteAsync(scenario);
        
        // Save test result
        await _storage.SaveTestResultAsync(result);
        
        Console.WriteLine($"\n{new string('=', 80)}");
        Console.WriteLine($"✅ Test execution completed!");
        Console.WriteLine($"{new string('=', 80)}");
        Console.WriteLine($"Status:      {(result.IsSuccess ? "✅ SUCCESS" : "❌ FAILED")}");
        Console.WriteLine($"Status Code: {result.StatusCode ?? 0}");
        Console.WriteLine($"Time:        {result.ExecutionTimeMs}ms");
        
        if (!string.IsNullOrEmpty(result.ErrorMessage))
        {
            Console.WriteLine($"\n❌ Error: {result.ErrorMessage}");
        }
        
        if (!string.IsNullOrEmpty(result.ResponseBody))
        {
            Console.WriteLine($"\n📄 Response:\n{result.ResponseBody}");
        }
        
        Console.WriteLine($"\n💡 Save this as a scenario with: dotnet run -- generate --name <name> --endpoint {endpoint}");
    }
}

