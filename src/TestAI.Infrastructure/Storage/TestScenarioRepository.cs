using System.Text.Json;
using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;
using DomainTestResult = TestAI.Domain.Entities.TestResult;

namespace TestAI.Infrastructure.Storage;

public class TestScenarioRepository : ITestScenarioRepository
{
    private readonly string _storagePath;
    private readonly JsonSerializerOptions _jsonOptions;

    public TestScenarioRepository(string? storagePath = null)
    {
        _storagePath = storagePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".testai",
            "scenarios.json");
        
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

    public async Task<List<TestScenario>> GetAllAsync()
    {
        if (!File.Exists(_storagePath))
        {
            return new List<TestScenario>();
        }

        try
        {
            var json = await File.ReadAllTextAsync(_storagePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<TestScenario>();
            }

            var scenarios = JsonSerializer.Deserialize<List<TestScenario>>(json, _jsonOptions);
            return scenarios ?? new List<TestScenario>();
        }
        catch
        {
            return new List<TestScenario>();
        }
    }

    public async Task<TestScenario?> GetByIdAsync(Guid id)
    {
        var scenarios = await GetAllAsync();
        return scenarios.FirstOrDefault(s => s.Id == id);
    }

    public async Task SaveAsync(TestScenario scenario)
    {
        var scenarios = await GetAllAsync();
        
        var existingIndex = scenarios.FindIndex(s => s.Id == scenario.Id);
        if (existingIndex >= 0)
        {
            scenarios[existingIndex] = scenario;
        }
        else
        {
            scenarios.Add(scenario);
        }

        var json = JsonSerializer.Serialize(scenarios, _jsonOptions);
        await File.WriteAllTextAsync(_storagePath, json);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var scenarios = await GetAllAsync();
        var scenario = scenarios.FirstOrDefault(s => s.Id == id);
        
        if (scenario == null)
        {
            return false;
        }

        scenarios.Remove(scenario);
        var json = JsonSerializer.Serialize(scenarios, _jsonOptions);
        await File.WriteAllTextAsync(_storagePath, json);
        return true;
    }

    public async Task SaveTestResultAsync(DomainTestResult result)
    {
        var resultsPath = Path.Combine(
            Path.GetDirectoryName(_storagePath) ?? string.Empty,
            "results.json");

        List<DomainTestResult> results;
        if (File.Exists(resultsPath))
        {
            try
            {
                var json = await File.ReadAllTextAsync(resultsPath);
                results = JsonSerializer.Deserialize<List<DomainTestResult>>(json, _jsonOptions) 
                    ?? new List<DomainTestResult>();
            }
            catch
            {
                results = new List<DomainTestResult>();
            }
        }
        else
        {
            results = new List<DomainTestResult>();
        }

        results.Add(result);
        var updatedJson = JsonSerializer.Serialize(results, _jsonOptions);
        await File.WriteAllTextAsync(resultsPath, updatedJson);
    }

    public async Task<List<DomainTestResult>> GetTestResultsAsync(Guid? scenarioId = null)
    {
        var resultsPath = Path.Combine(
            Path.GetDirectoryName(_storagePath) ?? string.Empty,
            "results.json");

        if (!File.Exists(resultsPath))
        {
            return new List<DomainTestResult>();
        }

        try
        {
            var json = await File.ReadAllTextAsync(resultsPath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<DomainTestResult>();
            }

            var results = JsonSerializer.Deserialize<List<DomainTestResult>>(json, _jsonOptions) 
                ?? new List<DomainTestResult>();

            if (scenarioId.HasValue)
            {
                return results.Where(r => r.TestScenarioId == scenarioId.Value).ToList();
            }

            return results;
        }
        catch
        {
            return new List<DomainTestResult>();
        }
    }
}

