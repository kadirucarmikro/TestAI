using System.Text.Json;
using TestAI.Domain.Entities;

namespace TestAI.Infrastructure.Storage;

public class TestSuiteRepository
{
    private readonly string _storagePath;
    private readonly JsonSerializerOptions _jsonOptions;

    public TestSuiteRepository(string? storagePath = null)
    {
        _storagePath = storagePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".testai",
            "suites.json");
        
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

    public async Task<List<TestSuite>> GetAllAsync()
    {
        if (!File.Exists(_storagePath))
        {
            return new List<TestSuite>();
        }

        try
        {
            var json = await File.ReadAllTextAsync(_storagePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<TestSuite>();
            }

            var suites = JsonSerializer.Deserialize<List<TestSuite>>(json, _jsonOptions);
            return suites ?? new List<TestSuite>();
        }
        catch
        {
            return new List<TestSuite>();
        }
    }

    public async Task<TestSuite?> GetByIdAsync(Guid id)
    {
        var suites = await GetAllAsync();
        return suites.FirstOrDefault(s => s.Id == id);
    }

    public async Task<TestSuite?> GetByNameAsync(string name)
    {
        var suites = await GetAllAsync();
        return suites.FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    public async Task SaveAsync(TestSuite suite)
    {
        var suites = await GetAllAsync();
        
        var existingIndex = suites.FindIndex(s => s.Id == suite.Id);
        if (existingIndex >= 0)
        {
            suites[existingIndex] = suite;
        }
        else
        {
            suites.Add(suite);
        }

        var json = JsonSerializer.Serialize(suites, _jsonOptions);
        await File.WriteAllTextAsync(_storagePath, json);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var suites = await GetAllAsync();
        var suite = suites.FirstOrDefault(s => s.Id == id);
        
        if (suite == null)
        {
            return false;
        }

        suites.Remove(suite);
        var json = JsonSerializer.Serialize(suites, _jsonOptions);
        await File.WriteAllTextAsync(_storagePath, json);
        return true;
    }
}

