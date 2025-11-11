using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;
using TestAI.Infrastructure.Storage;
using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class VersionCommandHandler : ICommandHandler
{
    private readonly ITestScenarioRepository _scenarioStorage;
    private readonly TestScenarioVersionRepository _versionStorage;

    public VersionCommandHandler(
        ITestScenarioRepository scenarioStorage,
        TestScenarioVersionRepository versionStorage)
    {
        _scenarioStorage = scenarioStorage;
        _versionStorage = versionStorage;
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
                await ListVersions(args);
                break;
            case "show":
                await ShowVersion(args);
                break;
            case "restore":
                await RestoreVersion(args);
                break;
            default:
                Console.WriteLine($"❌ Unknown subcommand: {subCommand}");
                PrintUsage();
                break;
        }
    }

    private async Task ListVersions(string[] args)
    {
        var idStr = ArgumentParser.GetArgValue(args, "--id") ?? throw new ArgumentException("--id is required");
        
        if (!Guid.TryParse(idStr, out var scenarioId))
        {
            Console.WriteLine("❌ Invalid GUID format for --id");
            return;
        }

        var scenario = await _scenarioStorage.GetByIdAsync(scenarioId);
        if (scenario == null)
        {
            Console.WriteLine($"❌ Test scenario with ID {scenarioId} not found.");
            return;
        }

        var versions = await _versionStorage.GetVersionsAsync(scenarioId);

        if (versions.Count == 0)
        {
            Console.WriteLine($"No versions found for scenario '{scenario.Name}'.");
            Console.WriteLine("💡 Versions are automatically created when scenarios are updated.");
            return;
        }

        Console.WriteLine($"\n📋 Versions for '{scenario.Name}' ({versions.Count}):\n");
        Console.WriteLine($"{"Version",-10} {"Created",-20} {"By",-20} {"Description"}");
        Console.WriteLine(new string('-', 100));

        foreach (var version in versions)
        {
            var createdDate = version.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");
            var description = version.ChangeDescription ?? "No description";
            if (description.Length > 50)
            {
                description = description.Substring(0, 47) + "...";
            }
            Console.WriteLine($"{version.VersionNumber,-10} {createdDate,-20} {version.CreatedBy ?? "N/A",-20} {description}");
        }

        Console.WriteLine($"\n💡 Use 'dotnet run -- version show --id {scenarioId} --version <number>' to see version details");
        Console.WriteLine($"💡 Use 'dotnet run -- version restore --id {scenarioId} --version <number>' to restore a version");
    }

    private async Task ShowVersion(string[] args)
    {
        var idStr = ArgumentParser.GetArgValue(args, "--id") ?? throw new ArgumentException("--id is required");
        var versionStr = ArgumentParser.GetArgValue(args, "--version") ?? throw new ArgumentException("--version is required");

        if (!Guid.TryParse(idStr, out var scenarioId))
        {
            Console.WriteLine("❌ Invalid GUID format for --id");
            return;
        }

        if (!int.TryParse(versionStr, out var versionNumber))
        {
            Console.WriteLine("❌ Invalid version number");
            return;
        }

        var version = await _versionStorage.GetVersionAsync(scenarioId, versionNumber);
        if (version == null)
        {
            Console.WriteLine($"❌ Version {versionNumber} not found for scenario {scenarioId}.");
            return;
        }

        Console.WriteLine($"\n📋 Version {version.VersionNumber} Details:");
        Console.WriteLine($"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
        Console.WriteLine($"Scenario ID:  {version.ScenarioId}");
        Console.WriteLine($"Version:      {version.VersionNumber}");
        Console.WriteLine($"Created:      {version.CreatedAt:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($"Created By:   {version.CreatedBy ?? "N/A"}");
        Console.WriteLine($"Description:  {version.ChangeDescription ?? "No description"}");
        Console.WriteLine($"\n💻 Test Code:\n{version.TestCode}");
    }

    private async Task RestoreVersion(string[] args)
    {
        var idStr = ArgumentParser.GetArgValue(args, "--id") ?? throw new ArgumentException("--id is required");
        var versionStr = ArgumentParser.GetArgValue(args, "--version") ?? throw new ArgumentException("--version is required");

        if (!Guid.TryParse(idStr, out var scenarioId))
        {
            Console.WriteLine("❌ Invalid GUID format for --id");
            return;
        }

        if (!int.TryParse(versionStr, out var versionNumber))
        {
            Console.WriteLine("❌ Invalid version number");
            return;
        }

        var scenario = await _scenarioStorage.GetByIdAsync(scenarioId);
        if (scenario == null)
        {
            Console.WriteLine($"❌ Test scenario with ID {scenarioId} not found.");
            return;
        }

        var version = await _versionStorage.GetVersionAsync(scenarioId, versionNumber);
        if (version == null)
        {
            Console.WriteLine($"❌ Version {versionNumber} not found.");
            return;
        }

        // Restore the test code from version
        scenario.TestCode = version.TestCode;
        scenario.UpdatedAt = DateTime.UtcNow;

        // Save current version before restoring
        await _versionStorage.SaveVersionAsync(scenario, $"Restored from version {versionNumber}");

        // Update scenario
        await _scenarioStorage.SaveAsync(scenario);

        Console.WriteLine($"✅ Scenario restored to version {versionNumber}!");
        Console.WriteLine($"📋 Scenario ID: {scenario.Id}");
        Console.WriteLine($"💡 A new version has been created to preserve the current state.");
    }

    private void PrintUsage()
    {
        Console.WriteLine("\nVersion Commands:");
        Console.WriteLine("  version list --id <guid>                            - List all versions of a scenario");
        Console.WriteLine("  version show --id <guid> --version <number>        - Show version details");
        Console.WriteLine("  version restore --id <guid> --version <number>     - Restore scenario to a version");
    }
}

