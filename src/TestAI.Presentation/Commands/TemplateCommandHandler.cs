using Microsoft.Extensions.DependencyInjection;
using TestAI.Application.DTOs;
using TestAI.Application.UseCases;
using TestAI.Domain.Enums;
using TestAI.Domain.Interfaces;
using TestAI.Infrastructure.Templates;
using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class TemplateCommandHandler : ICommandHandler
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ITestScenarioRepository _storage;
    private readonly TestTemplateRepository _templateRepository;

    public TemplateCommandHandler(
        IServiceProvider serviceProvider,
        ITestScenarioRepository storage)
    {
        _serviceProvider = serviceProvider;
        _storage = storage;
        _templateRepository = new TestTemplateRepository();
    }

    public async Task ExecuteAsync(string[] args)
    {
        if (args.Length < 2)
        {
            PrintUsage();
            return;
        }

        var subCommand = args[1].ToLower();

        switch (subCommand)
        {
            case "list":
                ListTemplates();
                break;
            case "generate":
                await GenerateFromTemplate(args);
                break;
            default:
                Console.WriteLine($"❌ Unknown subcommand: {subCommand}");
                PrintUsage();
                break;
        }
    }

    private void ListTemplates()
    {
        var templates = _templateRepository.GetAllTemplates();

        Console.WriteLine($"\n📋 Available Templates ({templates.Count}):\n");
        Console.WriteLine($"{"Name",-20} {"Description",-40} {"Type",-10} {"Method",-8} {"Framework",-10}");
        Console.WriteLine(new string('-', 100));

        foreach (var template in templates)
        {
            Console.WriteLine($"{template.Name,-20} {template.Description,-40} {template.ApiType,-10} {template.HttpMethod,-8} {template.Framework,-10}");
        }

        Console.WriteLine($"\n💡 Use template with: dotnet run -- template generate --template <name> --name <scenario-name> --endpoint <url>");
    }

    private async Task GenerateFromTemplate(string[] args)
    {
        var templateName = ArgumentParser.GetArgValue(args, "--template") ?? throw new ArgumentException("--template is required");
        var scenarioName = ArgumentParser.GetArgValue(args, "--name") ?? throw new ArgumentException("--name is required");
        var endpoint = ArgumentParser.GetArgValue(args, "--endpoint") ?? throw new ArgumentException("--endpoint is required");

        var template = _templateRepository.GetTemplate(templateName);
        if (template == null)
        {
            Console.WriteLine($"❌ Template '{templateName}' not found.");
            Console.WriteLine("💡 Use 'dotnet run -- template list' to see available templates.");
            return;
        }

        var useCase = _serviceProvider.GetRequiredService<GenerateTestScenarioUseCase>();

        // Use template defaults, but allow overrides
        var apiType = Enum.TryParse<ApiType>(ArgumentParser.GetArgValue(args, "--api-type") ?? template.ApiType.ToString(), out var at) ? at : template.ApiType;
        var framework = Enum.TryParse<TestFramework>(ArgumentParser.GetArgValue(args, "--framework") ?? template.Framework.ToString(), out var fw) ? fw : template.Framework;
        var method = ArgumentParser.GetArgValue(args, "--method") ?? template.HttpMethod;
        var body = ArgumentParser.GetArgValue(args, "--body") ?? template.DefaultRequestBody;
        var description = ArgumentParser.GetArgValue(args, "--description") ?? template.Description;

        var request = new GenerateTestScenarioRequest
        {
            Name = scenarioName,
            ApiEndpoint = endpoint,
            ApiType = apiType,
            Framework = framework,
            HttpMethod = method,
            RequestBody = body,
            Description = description,
            Headers = template.DefaultHeaders
        };

        Console.WriteLine($"Generating test scenario from template '{templateName}': {scenarioName}...");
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

    private void PrintUsage()
    {
        Console.WriteLine("\nTemplate Commands:");
        Console.WriteLine("  template list                                          - List available templates");
        Console.WriteLine("  template generate --template <name> --name <name> --endpoint <url> [options]");
        Console.WriteLine("                                                          - Generate scenario from template");
    }
}

