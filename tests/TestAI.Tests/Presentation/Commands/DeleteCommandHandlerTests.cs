using FluentAssertions;
using Moq;
using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;
using TestAI.Presentation.Commands;
using TestAI.Presentation.Helpers;
using Xunit;

namespace TestAI.Tests.Presentation.Commands;

public class DeleteCommandHandlerTests
{
    private readonly Mock<ITestScenarioRepository> _mockRepository;
    private readonly DeleteCommandHandler _handler;

    public DeleteCommandHandlerTests()
    {
        _mockRepository = new Mock<ITestScenarioRepository>();
        _handler = new DeleteCommandHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Delete_Scenario_When_Exists()
    {
        // Arrange
        var scenarioId = Guid.NewGuid();

        _mockRepository.Setup(r => r.DeleteAsync(scenarioId)).ReturnsAsync(true);

        // Act
        await _handler.ExecuteAsync(new[] { "--id", scenarioId.ToString() });

        // Assert
        _mockRepository.Verify(r => r.DeleteAsync(scenarioId), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Not_Delete_When_Scenario_Not_Found()
    {
        // Arrange
        var scenarioId = Guid.NewGuid();

        _mockRepository.Setup(r => r.DeleteAsync(scenarioId)).ReturnsAsync(false);

        // Act
        await _handler.ExecuteAsync(new[] { "--id", scenarioId.ToString() });

        // Assert
        _mockRepository.Verify(r => r.DeleteAsync(scenarioId), Times.Once);
    }
}

