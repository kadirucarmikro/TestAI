using FluentAssertions;
using Moq;
using Microsoft.Extensions.DependencyInjection;
using TestAI.Application.UseCases;
using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;
using TestAI.Presentation.Commands;
using TestAI.Presentation.Helpers;
using Xunit;
using DomainTestResult = TestAI.Domain.Entities.TestResult;

namespace TestAI.Tests.Presentation.Commands;

// Helper class for testing - name must match what ExecuteTestUseCase expects
public class RestApiTestExecutor : ITestExecutor
{
    private readonly DomainTestResult _result;

    public RestApiTestExecutor(DomainTestResult result)
    {
        _result = result;
    }

    public Task<DomainTestResult> ExecuteAsync(TestScenario scenario, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_result);
    }
}

public class RunCommandHandlerTests
{
    private readonly IServiceProvider _serviceProvider;
    private readonly Mock<ExecuteTestUseCase> _mockUseCase;
    private readonly Mock<ITestScenarioRepository> _mockStorage;
    private readonly RunCommandHandler _handler;

    public RunCommandHandlerTests()
    {
        _mockStorage = new Mock<ITestScenarioRepository>();
        _mockUseCase = new Mock<ExecuteTestUseCase>(
            Mock.Of<IServiceProvider>(),
            Mock.Of<Microsoft.Extensions.Logging.ILogger<ExecuteTestUseCase>>());
        
        // Use real ServiceCollection instead of mocking IServiceProvider
        var serviceCollection = new ServiceCollection();
        serviceCollection.AddSingleton(_mockUseCase.Object);
        _serviceProvider = serviceCollection.BuildServiceProvider();
        
        _handler = new RunCommandHandler(_serviceProvider, _mockStorage.Object);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Not_Throw_When_Id_Is_Missing()
    {
        // Arrange
        var args = Array.Empty<string>();

        // Act
        await _handler.ExecuteAsync(args);

        // Assert
        // Handler should not throw, just display a message
        _mockStorage.Verify(s => s.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Not_Throw_When_Id_Is_Invalid()
    {
        // Arrange
        var args = new[] { "--id", "invalid-guid" };

        // Act
        await _handler.ExecuteAsync(args);

        // Assert
        // Handler should not throw, just display a message
        _mockStorage.Verify(s => s.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Return_Early_When_Scenario_Not_Found()
    {
        // Arrange
        var id = Guid.NewGuid();
        var args = new[] { "--id", id.ToString() };
        
        _mockStorage.Setup(s => s.GetByIdAsync(id)).ReturnsAsync((TestScenario?)null);

        // Act
        await _handler.ExecuteAsync(args);

        // Assert
        _mockStorage.Verify(s => s.GetByIdAsync(id), Times.Once);
        // Note: We can't verify ExecuteTestUseCase since it's not virtual, but we verify storage wasn't called for saving results
        _mockStorage.Verify(s => s.SaveTestResultAsync(It.IsAny<DomainTestResult>()), Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Execute_And_Save_Result_When_Scenario_Exists()
    {
        // Arrange
        var id = Guid.NewGuid();
        var scenario = new TestScenario
        {
            Id = id,
            Name = "Test Scenario",
            ApiEndpoint = "https://api.example.com/test",
            ApiType = TestAI.Domain.Enums.ApiType.Rest
        };
        
        var args = new[] { "--id", id.ToString() };
        
        _mockStorage.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(scenario);
        
        // Create a real ExecuteTestUseCase with real dependencies
        var mockLogger = new Mock<Microsoft.Extensions.Logging.ILogger<ExecuteTestUseCase>>();
        var result = new DomainTestResult
        {
            Id = Guid.NewGuid(),
            TestScenarioId = id,
            IsSuccess = true,
            StatusCode = 200,
            ExecutionTimeMs = 100
        };
        
        // Create a mock executor with the correct name that ExecuteTestUseCase expects
        var mockExecutor = new Mock<TestAI.Domain.Interfaces.ITestExecutor>();
        mockExecutor.Setup(e => e.ExecuteAsync(scenario, It.IsAny<CancellationToken>())).ReturnsAsync(result);
        
        // Create a custom executor class that will be recognized by name
        var restExecutor = new RestApiTestExecutor(result);
        
        // Create service collection with real dependencies
        var serviceCollection = new ServiceCollection();
        serviceCollection.AddSingleton<TestAI.Domain.Interfaces.ITestExecutor>(restExecutor);
        var realServiceProvider = serviceCollection.BuildServiceProvider();
        
        var realUseCase = new ExecuteTestUseCase(realServiceProvider, mockLogger.Object);
        serviceCollection = new ServiceCollection();
        serviceCollection.AddSingleton(realUseCase);
        realServiceProvider = serviceCollection.BuildServiceProvider();
        
        var realHandler = new RunCommandHandler(realServiceProvider, _mockStorage.Object);

        // Act
        await realHandler.ExecuteAsync(args);

        // Assert
        _mockStorage.Verify(s => s.GetByIdAsync(id), Times.Once);
        _mockStorage.Verify(s => s.SaveTestResultAsync(It.IsAny<DomainTestResult>()), Times.Once);
    }
}

