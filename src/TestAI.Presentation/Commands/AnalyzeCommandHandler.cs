using Microsoft.Extensions.DependencyInjection;
using TestAI.Application.UseCases;
using TestAI.Domain.Interfaces;

namespace TestAI.Presentation.Commands;

public class AnalyzeCommandHandler : ICommandHandler
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ITestScenarioRepository _storage;

    public AnalyzeCommandHandler(IServiceProvider serviceProvider, ITestScenarioRepository storage)
    {
        _serviceProvider = serviceProvider;
        _storage = storage;
    }

    public async Task ExecuteAsync(string[] args)
    {
        var useCase = _serviceProvider.GetRequiredService<AnalyzeTestResultsUseCase>();
        var results = await _storage.GetTestResultsAsync();
        
        if (results.Count == 0)
        {
            Console.WriteLine("No test results found to analyze.");
            Console.WriteLine("Run some tests first with: dotnet run -- run --id <scenario-id>");
            return;
        }
        
        Console.WriteLine($"Analyzing {results.Count} test result(s)...");
        var analysis = await useCase.ExecuteAsync(results);
        
        Console.WriteLine("\n📊 Analysis Results:");
        Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
        Console.WriteLine(analysis);
    }
}

