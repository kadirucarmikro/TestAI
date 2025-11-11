using Microsoft.Extensions.DependencyInjection;
using TestAI.Application.UseCases;
using TestAI.Domain.Interfaces;
using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class RunCommandHandler : ICommandHandler
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ITestScenarioRepository _storage;

    public RunCommandHandler(IServiceProvider serviceProvider, ITestScenarioRepository storage)
    {
        _serviceProvider = serviceProvider;
        _storage = storage;
    }

    public async Task ExecuteAsync(string[] args)
    {
        try
        {
            var useCase = _serviceProvider.GetRequiredService<ExecuteTestUseCase>();
            var idStr = ArgumentParser.GetArgValue(args, "--id");
            
            if (string.IsNullOrWhiteSpace(idStr))
            {
                Console.WriteLine("❌ Error: --id parameter is required");
                Console.WriteLine("Usage: dotnet run -- run --id <guid>");
                return;
            }
            
            if (!Guid.TryParse(idStr, out var id))
            {
                Console.WriteLine($"❌ Error: Invalid GUID format: {idStr}");
                Console.WriteLine("Please provide a valid GUID. Use 'dotnet run -- list' to see scenario IDs.");
                return;
            }

            var scenario = await _storage.GetByIdAsync(id);
            
            if (scenario == null)
            {
                Console.WriteLine($"❌ Test scenario with ID {id} not found.");
                Console.WriteLine("Use 'dotnet run -- list' to see all scenarios.");
                return;
            }

            Console.WriteLine($"\n🚀 Running test scenario: {scenario.Name}");
            Console.WriteLine($"🔗 Endpoint: {scenario.ApiEndpoint}");
            Console.WriteLine();
            
            var result = await useCase.ExecuteAsync(scenario);
            
            // Save test result
            await _storage.SaveTestResultAsync(result);
            
            Console.WriteLine($"\n{new string('=', 80)}");
            Console.WriteLine($"✅ Test execution completed!");
            Console.WriteLine($"{new string('=', 80)}");
            Console.WriteLine($"Status:      {(result.IsSuccess ? "✅ SUCCESS" : "❌ FAILED")}");
            Console.WriteLine($"Status Code: {result.StatusCode ?? 0}");
            Console.WriteLine($"Time:        {result.ExecutionTimeMs}ms");
            Console.WriteLine($"Executed:    {result.ExecutedAt:yyyy-MM-dd HH:mm:ss}");
            
            if (!string.IsNullOrEmpty(result.ErrorMessage))
            {
                Console.WriteLine($"\n❌ Error: {result.ErrorMessage}");
            }
            
            if (!string.IsNullOrEmpty(result.ResponseBody))
            {
                Console.WriteLine($"\n📄 Response Body:\n{result.ResponseBody}");
            }
            
            Console.WriteLine($"\n💡 View all results with: dotnet run -- results");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error executing test: {ex.Message}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"   Details: {ex.InnerException.Message}");
            }
        }
    }
}

