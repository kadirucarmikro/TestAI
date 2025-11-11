using FluentAssertions;
using TestAI.Domain.Entities;
using DomainTestResult = TestAI.Domain.Entities.TestResult;

namespace TestAI.Tests.Domain.Entities;

public class TestResultTests
{
    [Fact]
    public void TestResult_Should_Initialize_With_Default_Values()
    {
        // Arrange & Act
        var result = new DomainTestResult();

        // Assert
        result.Id.Should().Be(Guid.Empty);
        result.TestScenarioId.Should().Be(Guid.Empty);
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().BeNull();
        result.StatusCode.Should().BeNull();
        result.ResponseBody.Should().BeNull();
        result.ExecutionTimeMs.Should().Be(0);
        result.ExecutedAt.Should().Be(DateTime.MinValue);
        result.ResponseHeaders.Should().BeNull();
        result.StackTrace.Should().BeNull();
    }

    [Fact]
    public void TestResult_Should_Set_Properties_Correctly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var scenarioId = Guid.NewGuid();
        var isSuccess = true;
        var statusCode = 200;
        var responseBody = "{\"id\":1,\"name\":\"John\"}";
        var executionTime = 150L;
        var executedAt = DateTime.UtcNow;

        // Act
        var result = new DomainTestResult
        {
            Id = id,
            TestScenarioId = scenarioId,
            IsSuccess = isSuccess,
            StatusCode = statusCode,
            ResponseBody = responseBody,
            ExecutionTimeMs = executionTime,
            ExecutedAt = executedAt
        };

        // Assert
        result.Id.Should().Be(id);
        result.TestScenarioId.Should().Be(scenarioId);
        result.IsSuccess.Should().Be(isSuccess);
        result.StatusCode.Should().Be(statusCode);
        result.ResponseBody.Should().Be(responseBody);
        result.ExecutionTimeMs.Should().Be(executionTime);
        result.ExecutedAt.Should().Be(executedAt);
    }

    [Fact]
    public void TestResult_Should_Support_Failed_Test()
    {
        // Arrange
        var errorMessage = "Connection timeout";
        var statusCode = 500;
        var stackTrace = "at System.Net.Http...";

        // Act
        var result = new DomainTestResult
        {
            IsSuccess = false,
            ErrorMessage = errorMessage,
            StatusCode = statusCode,
            StackTrace = stackTrace
        };

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be(errorMessage);
        result.StatusCode.Should().Be(statusCode);
        result.StackTrace.Should().Be(stackTrace);
    }

    [Fact]
    public void TestResult_Should_Support_ResponseHeaders()
    {
        // Arrange
        var headers = new Dictionary<string, string>
        {
            { "Content-Type", "application/json" },
            { "X-Rate-Limit", "100" }
        };

        // Act
        var result = new DomainTestResult
        {
            ResponseHeaders = headers
        };

        // Assert
        result.ResponseHeaders.Should().BeEquivalentTo(headers);
    }

    [Fact]
    public void TestResult_Should_Link_To_TestScenario()
    {
        // Arrange
        var scenario = new TestScenario
        {
            Id = Guid.NewGuid(),
            Name = "Test Scenario"
        };

        // Act
        var result = new DomainTestResult
        {
            TestScenario = scenario,
            TestScenarioId = scenario.Id
        };

        // Assert
        result.TestScenario.Should().Be(scenario);
        result.TestScenarioId.Should().Be(scenario.Id);
    }

    [Fact]
    public void TestResult_Should_Calculate_Execution_Time()
    {
        // Arrange
        var executionTime = 250L;

        // Act
        var result = new DomainTestResult
        {
            ExecutionTimeMs = executionTime
        };

        // Assert
        result.ExecutionTimeMs.Should().Be(executionTime);
        result.ExecutionTimeMs.Should().BeGreaterThan(0);
    }
}
