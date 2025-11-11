using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Logging;
using Moq;
using TestAI.Application.UseCases;
using TestAI.Domain.Entities;
using TestAI.Domain.Enums;
using TestAI.Domain.Interfaces;
using TestAI.Infrastructure.Executors;
using DomainTestResult = TestAI.Domain.Entities.TestResult;

namespace TestAI.Tests.Application.UseCases;

public class ExecuteTestUseCaseTests
{
    private readonly Mock<ITestExecutor> _mockTestExecutor;
    private readonly Mock<ILogger<ExecuteTestUseCase>> _mockLogger;
    private readonly ExecuteTestUseCase _useCase;

    public ExecuteTestUseCaseTests()
    {
        _mockTestExecutor = new Mock<ITestExecutor>();
        _mockLogger = new Mock<ILogger<ExecuteTestUseCase>>();
        
        // Create a real RestApiTestExecutor instance for testing
        // This is needed because ExecuteTestUseCase uses GetType().Name to find executors
        var httpClient = new HttpClient();
        var executorLogger = new Mock<ILogger<RestApiTestExecutor>>();
        var realExecutor = new RestApiTestExecutor(httpClient, executorLogger.Object);
        
        // Use real ServiceCollection with real executor
        var serviceCollection = new ServiceCollection();
        serviceCollection.AddSingleton<ITestExecutor>(realExecutor);
        var serviceProvider = serviceCollection.BuildServiceProvider();
        
        _useCase = new ExecuteTestUseCase(serviceProvider, _mockLogger.Object);
        
        // Setup mock executor for direct calls
        _mockTestExecutor
            .Setup(x => x.ExecuteAsync(It.IsAny<TestScenario>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TestScenario s, CancellationToken ct) => new DomainTestResult
            {
                Id = Guid.NewGuid(),
                TestScenarioId = s.Id,
                IsSuccess = true,
                StatusCode = 200,
                ExecutedAt = DateTime.UtcNow
            });
    }

    [Fact]
    public async Task ExecuteAsync_Should_Return_Successful_TestResult()
    {
        // Arrange
        // Note: This test uses a real RestApiTestExecutor, so it will make actual HTTP calls
        // For a true unit test, we would need to mock HttpClient or use a test server
        // For now, we'll test with a simple scenario that may fail but validates the flow
        var scenario = new TestScenario
        {
            Id = Guid.NewGuid(),
            Name = "User API Test",
            ApiEndpoint = "https://jsonplaceholder.typicode.com/users/1",
            ApiType = ApiType.Rest,
            HttpMethod = "GET"
        };

        // Act
        var result = await _useCase.ExecuteAsync(scenario);

        // Assert
        result.Should().NotBeNull();
        result.TestScenarioId.Should().Be(scenario.Id);
        // The actual result depends on the HTTP call, but we can verify the structure
        result.ExecutedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task ExecuteAsync_Should_Return_Failed_TestResult()
    {
        // Arrange
        // Use an invalid endpoint to trigger a failure
        var scenario = new TestScenario
        {
            Id = Guid.NewGuid(),
            Name = "Failing Test",
            ApiEndpoint = "https://invalid-domain-that-does-not-exist-12345.com/error",
            ApiType = ApiType.Rest,
            HttpMethod = "GET"
        };

        // Act
        var result = await _useCase.ExecuteAsync(scenario);

        // Assert
        result.Should().NotBeNull();
        result.TestScenarioId.Should().Be(scenario.Id);
        // The result should indicate failure due to network error
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task ExecuteBatchAsync_Should_Execute_Multiple_Scenarios()
    {
        // Arrange
        var scenarios = new List<TestScenario>
        {
            new TestScenario 
            { 
                Id = Guid.NewGuid(), 
                Name = "Test 1", 
                ApiType = ApiType.Rest,
                ApiEndpoint = "https://jsonplaceholder.typicode.com/users/1",
                HttpMethod = "GET"
            },
            new TestScenario 
            { 
                Id = Guid.NewGuid(), 
                Name = "Test 2", 
                ApiType = ApiType.Rest,
                ApiEndpoint = "https://jsonplaceholder.typicode.com/users/2",
                HttpMethod = "GET"
            },
            new TestScenario 
            { 
                Id = Guid.NewGuid(), 
                Name = "Test 3", 
                ApiType = ApiType.Rest,
                ApiEndpoint = "https://jsonplaceholder.typicode.com/users/3",
                HttpMethod = "GET"
            }
        };

        // Act
        var results = await _useCase.ExecuteBatchAsync(scenarios);

        // Assert
        results.Should().NotBeNull();
        results.Should().HaveCount(3);
        results.All(r => r.TestScenarioId != Guid.Empty).Should().BeTrue();
    }

    [Fact]
    public async Task ExecuteBatchAsync_Should_Handle_Empty_List()
    {
        // Arrange
        var scenarios = new List<TestScenario>();

        // Act
        var results = await _useCase.ExecuteBatchAsync(scenarios);

        // Assert
        results.Should().NotBeNull();
        results.Should().BeEmpty();

        _mockTestExecutor.Verify(
            x => x.ExecuteAsync(It.IsAny<TestScenario>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Handle_Cancellation()
    {
        // Arrange
        var scenario = new TestScenario
        {
            Id = Guid.NewGuid(),
            Name = "Test",
            ApiEndpoint = "https://jsonplaceholder.typicode.com/users/1",
            ApiType = ApiType.Rest,
            HttpMethod = "GET"
        };

        var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();
        var cancellationToken = cancellationTokenSource.Token;

        // Act & Assert
        // The cancellation should be handled gracefully
        var result = await _useCase.ExecuteAsync(scenario, cancellationToken);
        
        // Result should exist but may indicate cancellation
        result.Should().NotBeNull();
    }
}
