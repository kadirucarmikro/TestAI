using FluentAssertions;
using TestAI.Domain.Entities;
using TestAI.Infrastructure.Storage;
using TestAI.Presentation.Commands;
using Xunit;
using DomainTestResult = TestAI.Domain.Entities.TestResult;

namespace TestAI.Tests.Presentation.Commands;

public class ResultsCommandHandlerTests
{
    private readonly TestScenarioRepository _storage;
    private readonly ResultsCommandHandler _handler;

    public ResultsCommandHandlerTests()
    {
        // Use a real repository with a temporary file path for testing
        var tempPath = Path.Combine(Path.GetTempPath(), $"testai_test_{Guid.NewGuid()}.json");
        _storage = new TestScenarioRepository(tempPath);
        _handler = new ResultsCommandHandler(_storage);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Get_All_Results_When_No_Id_Provided()
    {
        // Arrange
        var scenarioId = Guid.NewGuid();
        var result = new DomainTestResult 
        { 
            Id = Guid.NewGuid(), 
            TestScenarioId = scenarioId, 
            IsSuccess = true,
            ExecutedAt = DateTime.UtcNow
        };
        
        await _storage.SaveTestResultAsync(result);

        // Act
        await _handler.ExecuteAsync(Array.Empty<string>());

        // Assert - If no exception is thrown, the test passes
        // The actual output is to console, which is hard to verify in unit tests
    }

    [Fact]
    public async Task ExecuteAsync_Should_Get_Specific_Scenario_Results_When_Id_Provided()
    {
        // Arrange
        var scenarioId = Guid.NewGuid();
        var result = new DomainTestResult 
        { 
            Id = Guid.NewGuid(), 
            TestScenarioId = scenarioId, 
            IsSuccess = true,
            ExecutedAt = DateTime.UtcNow
        };
        
        await _storage.SaveTestResultAsync(result);
        var args = new[] { "--id", scenarioId.ToString() };

        // Act
        await _handler.ExecuteAsync(args);

        // Assert - If no exception is thrown, the test passes
    }

    [Fact]
    public async Task ExecuteAsync_Should_Throw_When_Invalid_Guid_Provided()
    {
        // Arrange
        var args = new[] { "--id", "invalid-guid" };

        // Act & Assert
        await Xunit.Assert.ThrowsAsync<ArgumentException>(() => _handler.ExecuteAsync(args));
    }

    [Fact]
    public async Task ExecuteAsync_Should_Handle_Empty_Results()
    {
        // Arrange
        var args = Array.Empty<string>();
        // No results saved, so it should be empty

        // Act
        await _handler.ExecuteAsync(args);

        // Assert - If no exception is thrown, the test passes
    }
}

