using FluentAssertions;
using Moq;
using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;
using TestAI.Presentation.Commands;
using Xunit;

namespace TestAI.Tests.Presentation.Commands;

public class ShowCommandHandlerTests
{
    private readonly Mock<ITestScenarioRepository> _mockStorage;
    private readonly ShowCommandHandler _handler;

    public ShowCommandHandlerTests()
    {
        _mockStorage = new Mock<ITestScenarioRepository>();
        _handler = new ShowCommandHandler(_mockStorage.Object);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Throw_When_Id_Is_Missing()
    {
        // Arrange
        var args = Array.Empty<string>();

        // Act & Assert
        await Xunit.Assert.ThrowsAsync<ArgumentException>(() => _handler.ExecuteAsync(args));
    }

    [Fact]
    public async Task ExecuteAsync_Should_Throw_When_Id_Is_Invalid()
    {
        // Arrange
        var args = new[] { "--id", "invalid-guid" };

        // Act & Assert
        await Xunit.Assert.ThrowsAsync<ArgumentException>(() => _handler.ExecuteAsync(args));
    }

    [Fact]
    public async Task ExecuteAsync_Should_Not_Throw_When_Scenario_Not_Found()
    {
        // Arrange
        var id = Guid.NewGuid();
        var args = new[] { "--id", id.ToString() };
        
        _mockStorage.Setup(s => s.GetByIdAsync(id)).ReturnsAsync((TestScenario?)null);

        // Act
        await _handler.ExecuteAsync(args);

        // Assert
        _mockStorage.Verify(s => s.GetByIdAsync(id), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Display_Scenario_Details_When_Found()
    {
        // Arrange
        var id = Guid.NewGuid();
        var scenario = new TestScenario
        {
            Id = id,
            Name = "Test Scenario",
            Description = "Test Description",
            ApiEndpoint = "https://api.example.com/test",
            HttpMethod = "GET",
            CreatedAt = DateTime.UtcNow
        };
        
        var args = new[] { "--id", id.ToString() };
        
        _mockStorage.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(scenario);

        // Act
        await _handler.ExecuteAsync(args);

        // Assert
        _mockStorage.Verify(s => s.GetByIdAsync(id), Times.Once);
    }
}

