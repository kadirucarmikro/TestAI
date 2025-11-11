using System.Text.Json;
using TestAI.Domain.Entities;

namespace TestAI.Infrastructure.Storage;

public class TestScenarioVersionRepository
{
    private readonly string _storagePath;
    private readonly JsonSerializerOptions _jsonOptions;

    public TestScenarioVersionRepository(string? storagePath = null)
    {
        _storagePath = storagePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".testai",
            "scenario-versions.json");
        
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        // Ensure directory exists
        var directory = Path.GetDirectoryName(_storagePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    public async Task<List<TestScenarioVersion>> GetVersionsAsync(Guid scenarioId)
    {
        var allVersions = await GetAllVersionsAsync();
        return allVersions
            .Where(v => v.ScenarioId == scenarioId)
            .OrderByDescending(v => v.VersionNumber)
            .ToList();
    }

    public async Task<TestScenarioVersion?> GetVersionAsync(Guid scenarioId, int versionNumber)
    {
        var versions = await GetVersionsAsync(scenarioId);
        return versions.FirstOrDefault(v => v.VersionNumber == versionNumber);
    }

    public async Task<TestScenarioVersion> SaveVersionAsync(TestScenario scenario, string? changeDescription = null)
    {
        var allVersions = await GetAllVersionsAsync();
        var existingVersions = allVersions.Where(v => v.ScenarioId == scenario.Id).ToList();
        
        var maxVersion = existingVersions.Any() 
            ? existingVersions.Max(v => v.VersionNumber) 
            : 0;

        var version = new TestScenarioVersion
        {
            Id = Guid.NewGuid(),
            ScenarioId = scenario.Id,
            VersionNumber = maxVersion + 1,
            TestCode = scenario.TestCode,
            ChangeDescription = changeDescription,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = Environment.UserName
        };

        allVersions.Add(version);
        var json = JsonSerializer.Serialize(allVersions, _jsonOptions);
        await File.WriteAllTextAsync(_storagePath, json);

        return version;
    }

    private async Task<List<TestScenarioVersion>> GetAllVersionsAsync()
    {
        if (!File.Exists(_storagePath))
        {
            return new List<TestScenarioVersion>();
        }

        try
        {
            var json = await File.ReadAllTextAsync(_storagePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<TestScenarioVersion>();
            }

            var versions = JsonSerializer.Deserialize<List<TestScenarioVersion>>(json, _jsonOptions);
            return versions ?? new List<TestScenarioVersion>();
        }
        catch
        {
            return new List<TestScenarioVersion>();
        }
    }
}

