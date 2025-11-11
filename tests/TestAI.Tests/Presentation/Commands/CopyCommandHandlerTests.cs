using FluentAssertions;
using Moq;
using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;
using TestAI.Presentation.Commands;
using Xunit;

namespace TestAI.Tests.Presentation.Commands;

public class CopyCommandHandlerTests
{
    private readonly Mock<ITestScenarioRepository> _mockRepository;
    private readonly CopyCommandHandler _handler;

    public CopyCommandHandlerTests()
    {
        _mockRepository = new Mock<ITestScenarioRepository>();
        _handler = new CopyCommandHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Copy_Scenario_With_New_Name()
    {
        // Arrange
        var originalId = Guid.NewGuid();
        var originalScenario = new TestScenario
        {
            Id = originalId,
            Name = "OriginalTest",
            ApiEndpoint = "https://api.example.com/test",
            TestCode = "public void Test() { }"
        };

        _mockRepository.Setup(r => r.GetByIdAsync(originalId)).ReturnsAsync(originalScenario);
        _mockRepository.Setup(r => r.SaveAsync(It.IsAny<TestScenario>())).Returns(Task.CompletedTask);

        // Act
        await _handler.ExecuteAsync(new[] { "--id", originalId.ToString(), "--name", "CopiedTest" });

        // Assert
        _mockRepository.Verify(r => r.GetByIdAsync(originalId), Times.Once);
        _mockRepository.Verify(r => r.SaveAsync(It.Is<TestScenario>(s => 
            s.Name == "CopiedTest" && 
            s.Id != originalId &&
            s.ApiEndpoint == originalScenario.ApiEndpoint)), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Not_Throw_When_Scenario_Not_Found()
    {
        // Arrange
        var scenarioId = Guid.NewGuid();
        _mockRepository.Setup(r => r.GetByIdAsync(scenarioId)).ReturnsAsync((TestScenario?)null);

        // Act
        await _handler.ExecuteAsync(new[] { "--id", scenarioId.ToString(), "--name", "NewName" });

        // Assert
        _mockRepository.Verify(r => r.GetByIdAsync(scenarioId), Times.Once);
        _mockRepository.Verify(r => r.SaveAsync(It.IsAny<TestScenario>()), Times.Never);
    }
}

