using Microsoft.Extensions.DependencyInjection;
using TestAI.Application.DTOs;
using TestAI.Application.UseCases;
using TestAI.Domain.Enums;
using TestAI.Domain.Interfaces;
using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class GenerateCommandHandler : ICommandHandler
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ITestScenarioRepository _storage;

    public GenerateCommandHandler(IServiceProvider serviceProvider, ITestScenarioRepository storage)
    {
        _serviceProvider = serviceProvider;
        _storage = storage;
    }

    public async Task ExecuteAsync(string[] args)
    {
        try
        {
            var useCase = _serviceProvider.GetRequiredService<GenerateTestScenarioUseCase>();
            var name = ArgumentParser.GetArgValue(args, "--name");
            var endpoint = ArgumentParser.GetArgValue(args, "--endpoint");
            
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("❌ Error: --name parameter is required");
                Console.WriteLine("Usage: dotnet run -- generate --name <name> --endpoint <url> [options]");
                return;
            }
            
            if (string.IsNullOrWhiteSpace(endpoint))
            {
                Console.WriteLine("❌ Error: --endpoint parameter is required");
                Console.WriteLine("Usage: dotnet run -- generate --name <name> --endpoint <url> [options]");
                return;
            }
            
            if (!Uri.TryCreate(endpoint, UriKind.Absolute, out var uri))
            {
                Console.WriteLine($"❌ Error: Invalid endpoint URL format: {endpoint}");
                return;
            }
            
            var apiType = Enum.TryParse<ApiType>(ArgumentParser.GetArgValue(args, "--api-type") ?? "Rest", out var at) ? at : ApiType.Rest;
            var framework = Enum.TryParse<TestFramework>(ArgumentParser.GetArgValue(args, "--framework") ?? "xUnit", out var fw) ? fw : TestFramework.xUnit;
            var method = ArgumentParser.GetArgValue(args, "--method") ?? "GET";
            var body = ArgumentParser.GetArgValue(args, "--body");
            var description = ArgumentParser.GetArgValue(args, "--description") ?? string.Empty;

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
            
            // Save the scenario
            await _storage.SaveAsync(response.TestScenario);
            
            Console.WriteLine($"\n✅ Test scenario generated and saved successfully!");
            Console.WriteLine($"📋 ID: {response.TestScenario.Id}");
            Console.WriteLine($"📝 Name: {response.TestScenario.Name}");
            Console.WriteLine($"🔗 Endpoint: {response.TestScenario.ApiEndpoint}");
            Console.WriteLine($"\n💻 Generated Code:\n{response.GeneratedCode}");
            Console.WriteLine($"\n💡 Tip: Run this scenario with: dotnet run -- run --id {response.TestScenario.Id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error generating test scenario: {ex.Message}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"   Details: {ex.InnerException.Message}");
            }
        }
    }
}

