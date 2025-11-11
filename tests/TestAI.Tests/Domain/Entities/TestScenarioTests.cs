using FluentAssertions;
using TestAI.Domain.Entities;
using TestAI.Domain.Enums;

namespace TestAI.Tests.Domain.Entities;

public class TestScenarioTests
{
    [Fact]
    public void TestScenario_Should_Initialize_With_Default_Values()
    {
        // Arrange & Act
        var scenario = new TestScenario();

        // Assert
        scenario.Id.Should().Be(Guid.Empty);
        scenario.Name.Should().BeEmpty();
        scenario.Description.Should().BeEmpty();
        scenario.TestCode.Should().BeEmpty();
        scenario.ApiEndpoint.Should().BeEmpty();
        scenario.HttpMethod.Should().BeEmpty();
        scenario.CreatedAt.Should().Be(DateTime.MinValue);
        scenario.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public void TestScenario_Should_Set_Properties_Correctly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "User API Test";
        var description = "Test user API endpoint";
        var testCode = "public void Test() { }";
        var endpoint = "https://api.example.com/users";
        var httpMethod = "GET";
        var createdAt = DateTime.UtcNow;

        // Act
        var scenario = new TestScenario
        {
            Id = id,
            Name = name,
            Description = description,
            TestCode = testCode,
            Framework = TestFramework.xUnit,
            ApiType = ApiType.Rest,
            ApiEndpoint = endpoint,
            HttpMethod = httpMethod,
            CreatedAt = createdAt
        };

        // Assert
        scenario.Id.Should().Be(id);
        scenario.Name.Should().Be(name);
        scenario.Description.Should().Be(description);
        scenario.TestCode.Should().Be(testCode);
        scenario.Framework.Should().Be(TestFramework.xUnit);
        scenario.ApiType.Should().Be(ApiType.Rest);
        scenario.ApiEndpoint.Should().Be(endpoint);
        scenario.HttpMethod.Should().Be(httpMethod);
        scenario.CreatedAt.Should().Be(createdAt);
    }

    [Fact]
    public void TestScenario_Should_Support_Optional_Properties()
    {
        // Arrange
        var requestBody = "{\"name\":\"John\"}";
        var headers = new Dictionary<string, string> { { "Authorization", "Bearer token" } };
        var className = "UserApiTests";
        var methodName = "GetUser_Should_Return_200";

        // Act
        var scenario = new TestScenario
        {
            RequestBody = requestBody,
            Headers = headers,
            ClassName = className,
            MethodName = methodName
        };

        // Assert
        scenario.RequestBody.Should().Be(requestBody);
        scenario.Headers.Should().BeEquivalentTo(headers);
        scenario.ClassName.Should().Be(className);
        scenario.MethodName.Should().Be(methodName);
    }

    [Fact]
    public void TestScenario_Should_Support_All_Frameworks()
    {
        // Arrange & Act
        var xunitScenario = new TestScenario { Framework = TestFramework.xUnit };
        var nunitScenario = new TestScenario { Framework = TestFramework.NUnit };
        var mstestScenario = new TestScenario { Framework = TestFramework.MSTest };

        // Assert
        xunitScenario.Framework.Should().Be(TestFramework.xUnit);
        nunitScenario.Framework.Should().Be(TestFramework.NUnit);
        mstestScenario.Framework.Should().Be(TestFramework.MSTest);
    }

    [Fact]
    public void TestScenario_Should_Support_All_ApiTypes()
    {
        // Arrange & Act
        var restScenario = new TestScenario { ApiType = ApiType.Rest };
        var soapScenario = new TestScenario { ApiType = ApiType.Soap };

        // Assert
        restScenario.ApiType.Should().Be(ApiType.Rest);
        soapScenario.ApiType.Should().Be(ApiType.Soap);
    }

    [Fact]
    public void TestScenario_UpdatedAt_Should_Be_Null_Initially()
    {
        // Arrange & Act
        var scenario = new TestScenario();

        // Assert
        scenario.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public void TestScenario_Should_Allow_Setting_UpdatedAt()
    {
        // Arrange
        var updatedAt = DateTime.UtcNow;

        // Act
        var scenario = new TestScenario
        {
            UpdatedAt = updatedAt
        };

        // Assert
        scenario.UpdatedAt.Should().Be(updatedAt);
    }
}
