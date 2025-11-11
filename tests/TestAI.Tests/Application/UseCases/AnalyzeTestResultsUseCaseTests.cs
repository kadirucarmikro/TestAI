using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using TestAI.Application.UseCases;
using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;
using DomainTestResult = TestAI.Domain.Entities.TestResult;

namespace TestAI.Tests.Application.UseCases;

public class AnalyzeTestResultsUseCaseTests
{
    private readonly Mock<IAIService> _mockAIService;
    private readonly Mock<ILogger<AnalyzeTestResultsUseCase>> _mockLogger;
    private readonly AnalyzeTestResultsUseCase _useCase;

    public AnalyzeTestResultsUseCaseTests()
    {
        _mockAIService = new Mock<IAIService>();
        _mockLogger = new Mock<ILogger<AnalyzeTestResultsUseCase>>();
        _useCase = new AnalyzeTestResultsUseCase(_mockAIService.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Analyze_Test_Results_Successfully()
    {
        // Arrange
        var results = new List<DomainTestResult>
        {
            new DomainTestResult
            {
                Id = Guid.NewGuid(),
                IsSuccess = true,
                StatusCode = 200,
                ExecutionTimeMs = 150
            },
            new DomainTestResult
            {
                Id = Guid.NewGuid(),
                IsSuccess = false,
                StatusCode = 500,
                ExecutionTimeMs = 200
            }
        };

        var expectedAnalysis = "Test analysis: 50% success rate, average execution time: 175ms";

        _mockAIService
            .Setup(x => x.AnalyzeTestResultsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedAnalysis);

        // Act
        var result = await _useCase.ExecuteAsync(results);

        // Assert
        result.Should().NotBeNull();
        result.Should().Be(expectedAnalysis);

        _mockAIService.Verify(
            x => x.AnalyzeTestResultsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Handle_Empty_Results()
    {
        // Arrange
        var results = new List<DomainTestResult>();
        var expectedAnalysis = "No test results to analyze";

        _mockAIService
            .Setup(x => x.AnalyzeTestResultsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedAnalysis);

        // Act
        var result = await _useCase.ExecuteAsync(results);

        // Assert
        result.Should().NotBeNull();
        result.Should().Be(expectedAnalysis);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Handle_Multiple_Results()
    {
        // Arrange
        var results = Enumerable.Range(1, 10)
            .Select(i => new DomainTestResult
            {
                Id = Guid.NewGuid(),
                IsSuccess = i % 2 == 0,
                StatusCode = i % 2 == 0 ? 200 : 500,
                ExecutionTimeMs = i * 10
            })
            .ToList();

        var expectedAnalysis = "Analyzed 10 test results";

        _mockAIService
            .Setup(x => x.AnalyzeTestResultsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedAnalysis);

        // Act
        var result = await _useCase.ExecuteAsync(results);

        // Assert
        result.Should().NotBeNull();
        result.Should().Be(expectedAnalysis);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Handle_Cancellation()
    {
        // Arrange
        var results = new List<DomainTestResult>
        {
            new DomainTestResult { Id = Guid.NewGuid(), IsSuccess = true }
        };

        var cancellationToken = new CancellationToken(true);

        _mockAIService
            .Setup(x => x.AnalyzeTestResultsAsync(It.IsAny<string>(), cancellationToken))
            .ThrowsAsync(new OperationCanceledException());

        // Act & Assert
        await Xunit.Assert.ThrowsAsync<OperationCanceledException>(
            () => _useCase.ExecuteAsync(results, cancellationToken));
    }
}
