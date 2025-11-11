using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using TestAI.Application.DTOs;
using TestAI.Application.UseCases;
using TestAI.Domain.Entities;
using TestAI.Domain.Enums;
using TestAI.Domain.Interfaces;

namespace TestAI.Tests.Application.UseCases;

public class GenerateTestScenarioUseCaseTests
{
    private readonly Mock<IAIService> _mockAIService;
    private readonly Mock<ITestFrameworkGenerator> _mockFrameworkGenerator;
    private readonly Mock<ILogger<GenerateTestScenarioUseCase>> _mockLogger;
    private readonly GenerateTestScenarioUseCase _useCase;

    public GenerateTestScenarioUseCaseTests()
    {
        _mockAIService = new Mock<IAIService>();
        _mockFrameworkGenerator = new Mock<ITestFrameworkGenerator>();
        _mockLogger = new Mock<ILogger<GenerateTestScenarioUseCase>>();
        _useCase = new GenerateTestScenarioUseCase(
            _mockAIService.Object,
            _mockFrameworkGenerator.Object,
            _mockLogger.Object);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Generate_Test_Scenario_Successfully()
    {
        // Arrange
        var request = new GenerateTestScenarioRequest
        {
            Name = "User API Test",
            Description = "Test user endpoint",
            ApiEndpoint = "https://api.example.com/users",
            ApiType = ApiType.Rest,
            Framework = TestFramework.xUnit,
            HttpMethod = "GET"
        };

        var generatedCode = "public class UserApiTest { [Fact] public void Test() { } }";

        _mockAIService
            .Setup(x => x.GenerateTestCodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(generatedCode);

        // Act
        var result = await _useCase.ExecuteAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.TestScenario.Should().NotBeNull();
        result.TestScenario.Id.Should().NotBeEmpty();
        result.TestScenario.Name.Should().Be(request.Name);
        result.TestScenario.Description.Should().Be(request.Description);
        result.TestScenario.ApiEndpoint.Should().Be(request.ApiEndpoint);
        result.TestScenario.ApiType.Should().Be(request.ApiType);
        result.TestScenario.Framework.Should().Be(request.Framework);
        result.TestScenario.HttpMethod.Should().Be(request.HttpMethod);
        result.TestScenario.TestCode.Should().Be(generatedCode);
        result.TestScenario.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        result.GeneratedCode.Should().Be(generatedCode);

        _mockAIService.Verify(
            x => x.GenerateTestCodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Include_RequestBody_When_Provided()
    {
        // Arrange
        var request = new GenerateTestScenarioRequest
        {
            Name = "Create User Test",
            ApiEndpoint = "https://api.example.com/users",
            ApiType = ApiType.Rest,
            Framework = TestFramework.xUnit,
            HttpMethod = "POST",
            RequestBody = "{\"name\":\"John\"}"
        };

        var generatedCode = "public class CreateUserTest { }";

        _mockAIService
            .Setup(x => x.GenerateTestCodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(generatedCode);

        // Act
        var result = await _useCase.ExecuteAsync(request);

        // Assert
        result.TestScenario.RequestBody.Should().Be(request.RequestBody);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Include_Headers_When_Provided()
    {
        // Arrange
        var headers = new Dictionary<string, string>
        {
            { "Authorization", "Bearer token" },
            { "Content-Type", "application/json" }
        };

        var request = new GenerateTestScenarioRequest
        {
            Name = "Authenticated Test",
            ApiEndpoint = "https://api.example.com/users",
            ApiType = ApiType.Rest,
            Framework = TestFramework.xUnit,
            Headers = headers
        };

        var generatedCode = "public class Test { }";

        _mockAIService
            .Setup(x => x.GenerateTestCodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(generatedCode);

        // Act
        var result = await _useCase.ExecuteAsync(request);

        // Assert
        result.TestScenario.Headers.Should().BeEquivalentTo(headers);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Support_All_Frameworks()
    {
        // Arrange
        var frameworks = new[] { TestFramework.xUnit, TestFramework.NUnit, TestFramework.MSTest };
        var generatedCode = "public class Test { }";

        _mockAIService
            .Setup(x => x.GenerateTestCodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(generatedCode);

        foreach (var framework in frameworks)
        {
            var request = new GenerateTestScenarioRequest
            {
                Name = $"Test {framework}",
                ApiEndpoint = "https://api.example.com",
                ApiType = ApiType.Rest,
                Framework = framework
            };

            // Act
            var result = await _useCase.ExecuteAsync(request);

            // Assert
            result.TestScenario.Framework.Should().Be(framework);
        }
    }

    [Fact]
    public async Task ExecuteAsync_Should_Handle_Cancellation()
    {
        // Arrange
        var request = new GenerateTestScenarioRequest
        {
            Name = "Test",
            ApiEndpoint = "https://api.example.com",
            ApiType = ApiType.Rest,
            Framework = TestFramework.xUnit
        };

        var cancellationToken = new CancellationToken(true);

        _mockAIService
            .Setup(x => x.GenerateTestCodeAsync(It.IsAny<string>(), cancellationToken))
            .ThrowsAsync(new OperationCanceledException());

        // Act & Assert
        await Xunit.Assert.ThrowsAsync<OperationCanceledException>(
            () => _useCase.ExecuteAsync(request, cancellationToken));
    }
}
