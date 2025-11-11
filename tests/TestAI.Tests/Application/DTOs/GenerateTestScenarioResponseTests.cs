using FluentAssertions;
using TestAI.Application.DTOs;
using TestAI.Domain.Entities;
using TestAI.Domain.Enums;

namespace TestAI.Tests.Application.DTOs;

public class GenerateTestScenarioResponseTests
{
    [Fact]
    public void GenerateTestScenarioResponse_Should_Initialize_With_Default_Values()
    {
        // Arrange & Act
        var response = new GenerateTestScenarioResponse();

        // Assert
        response.TestScenario.Should().BeNull();
        response.GeneratedCode.Should().BeEmpty();
    }

    [Fact]
    public void GenerateTestScenarioResponse_Should_Set_Properties_Correctly()
    {
        // Arrange
        var scenario = new TestScenario
        {
            Id = Guid.NewGuid(),
            Name = "User API Test",
            ApiEndpoint = "https://api.example.com/users",
            Framework = TestFramework.xUnit,
            ApiType = ApiType.Rest
        };

        var generatedCode = "public class UserApiTest { [Fact] public void Test() { } }";

        // Act
        var response = new GenerateTestScenarioResponse
        {
            TestScenario = scenario,
            GeneratedCode = generatedCode
        };

        // Assert
        response.TestScenario.Should().Be(scenario);
        response.GeneratedCode.Should().Be(generatedCode);
    }

    [Fact]
    public void GenerateTestScenarioResponse_Should_Link_TestScenario_And_GeneratedCode()
    {
        // Arrange
        var scenario = new TestScenario
        {
            Id = Guid.NewGuid(),
            Name = "Test",
            TestCode = "original code"
        };

        var generatedCode = "updated code";

        // Act
        var response = new GenerateTestScenarioResponse
        {
            TestScenario = scenario,
            GeneratedCode = generatedCode
        };

        // Assert
        response.TestScenario.Should().NotBeNull();
        response.GeneratedCode.Should().Be(generatedCode);
        response.TestScenario.Id.Should().Be(scenario.Id);
    }
}
