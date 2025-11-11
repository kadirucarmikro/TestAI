using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using TestAI.Application.UseCases;
using TestAI.Domain.Entities;
using TestAI.Domain.Enums;
using TestAI.Domain.Interfaces;

namespace TestAI.Tests.Application.UseCases;

public class UpdateTestScenarioUseCaseTests
{
    private readonly Mock<IAIService> _mockAIService;
    private readonly Mock<ILogger<UpdateTestScenarioUseCase>> _mockLogger;
    private readonly UpdateTestScenarioUseCase _useCase;

    public UpdateTestScenarioUseCaseTests()
    {
        _mockAIService = new Mock<IAIService>();
        _mockLogger = new Mock<ILogger<UpdateTestScenarioUseCase>>();
        _useCase = new UpdateTestScenarioUseCase(_mockAIService.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Update_Test_Code_Successfully()
    {
        // Arrange
        var existingScenario = new TestScenario
        {
            Id = Guid.NewGuid(),
            Name = "Original Test",
            TestCode = "public void OriginalTest() { }",
            CreatedAt = DateTime.UtcNow.AddDays(-1)
        };

        var changes = "Add timeout handling";
        var updatedCode = "public void OriginalTest() { /* timeout added */ }";

        _mockAIService
            .Setup(x => x.UpdateTestCodeAsync(existingScenario.TestCode, changes, It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedCode);

        // Act
        var result = await _useCase.ExecuteAsync(existingScenario, changes);

        // Assert
        result.Should().NotBeNull();
        result.TestCode.Should().Be(updatedCode);
        result.UpdatedAt.Should().NotBeNull();
        result.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        result.CreatedAt.Should().Be(existingScenario.CreatedAt);

        _mockAIService.Verify(
            x => x.UpdateTestCodeAsync("public void OriginalTest() { }", changes, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Preserve_Other_Properties()
    {
        // Arrange
        var originalId = Guid.NewGuid();
        var originalName = "Test Scenario";
        var originalEndpoint = "https://api.example.com";

        var existingScenario = new TestScenario
        {
            Id = originalId,
            Name = originalName,
            ApiEndpoint = originalEndpoint,
            TestCode = "original code",
            CreatedAt = DateTime.UtcNow.AddDays(-1)
        };

        var updatedCode = "updated code";

        _mockAIService
            .Setup(x => x.UpdateTestCodeAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedCode);

        // Act
        var result = await _useCase.ExecuteAsync(existingScenario, "changes");

        // Assert
        result.Id.Should().Be(originalId);
        result.Name.Should().Be(originalName);
        result.ApiEndpoint.Should().Be(originalEndpoint);
        result.TestCode.Should().Be(updatedCode);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Handle_Cancellation()
    {
        // Arrange
        var scenario = new TestScenario
        {
            Id = Guid.NewGuid(),
            TestCode = "original code"
        };

        var cancellationToken = new CancellationToken(true);

        _mockAIService
            .Setup(x => x.UpdateTestCodeAsync(It.IsAny<string>(), It.IsAny<string>(), cancellationToken))
            .ThrowsAsync(new OperationCanceledException());

        // Act & Assert
        await Xunit.Assert.ThrowsAsync<OperationCanceledException>(
            () => _useCase.ExecuteAsync(scenario, "changes", cancellationToken));
    }
}
