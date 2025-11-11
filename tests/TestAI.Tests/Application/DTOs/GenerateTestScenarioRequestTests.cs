using FluentAssertions;
using TestAI.Application.DTOs;
using TestAI.Domain.Enums;

namespace TestAI.Tests.Application.DTOs;

public class GenerateTestScenarioRequestTests
{
    [Fact]
    public void GenerateTestScenarioRequest_Should_Initialize_With_Default_Values()
    {
        // Arrange & Act
        var request = new GenerateTestScenarioRequest();

        // Assert
        request.Name.Should().BeEmpty();
        request.Description.Should().BeEmpty();
        request.ApiEndpoint.Should().BeEmpty();
        request.HttpMethod.Should().Be("GET");
        request.RequestBody.Should().BeNull();
        request.Headers.Should().BeNull();
        request.ClassName.Should().BeNull();
        request.MethodName.Should().BeNull();
    }

    [Fact]
    public void GenerateTestScenarioRequest_Should_Set_Properties_Correctly()
    {
        // Arrange
        var name = "User API Test";
        var description = "Test user endpoint";
        var endpoint = "https://api.example.com/users";
        var httpMethod = "POST";
        var requestBody = "{\"name\":\"John\"}";

        // Act
        var request = new GenerateTestScenarioRequest
        {
            Name = name,
            Description = description,
            ApiEndpoint = endpoint,
            ApiType = ApiType.Rest,
            Framework = TestFramework.xUnit,
            HttpMethod = httpMethod,
            RequestBody = requestBody
        };

        // Assert
        request.Name.Should().Be(name);
        request.Description.Should().Be(description);
        request.ApiEndpoint.Should().Be(endpoint);
        request.ApiType.Should().Be(ApiType.Rest);
        request.Framework.Should().Be(TestFramework.xUnit);
        request.HttpMethod.Should().Be(httpMethod);
        request.RequestBody.Should().Be(requestBody);
    }

    [Fact]
    public void GenerateTestScenarioRequest_Should_Support_All_Frameworks()
    {
        // Arrange & Act
        var xunitRequest = new GenerateTestScenarioRequest { Framework = TestFramework.xUnit };
        var nunitRequest = new GenerateTestScenarioRequest { Framework = TestFramework.NUnit };
        var mstestRequest = new GenerateTestScenarioRequest { Framework = TestFramework.MSTest };

        // Assert
        xunitRequest.Framework.Should().Be(TestFramework.xUnit);
        nunitRequest.Framework.Should().Be(TestFramework.NUnit);
        mstestRequest.Framework.Should().Be(TestFramework.MSTest);
    }

    [Fact]
    public void GenerateTestScenarioRequest_Should_Support_All_ApiTypes()
    {
        // Arrange & Act
        var restRequest = new GenerateTestScenarioRequest { ApiType = ApiType.Rest };
        var soapRequest = new GenerateTestScenarioRequest { ApiType = ApiType.Soap };

        // Assert
        restRequest.ApiType.Should().Be(ApiType.Rest);
        soapRequest.ApiType.Should().Be(ApiType.Soap);
    }

    [Fact]
    public void GenerateTestScenarioRequest_Should_Support_Headers()
    {
        // Arrange
        var headers = new Dictionary<string, string>
        {
            { "Authorization", "Bearer token" },
            { "Content-Type", "application/json" }
        };

        // Act
        var request = new GenerateTestScenarioRequest
        {
            Headers = headers
        };

        // Assert
        request.Headers.Should().BeEquivalentTo(headers);
    }

    [Fact]
    public void GenerateTestScenarioRequest_Should_Support_Optional_Properties()
    {
        // Arrange
        var className = "UserApiTests";
        var methodName = "GetUser_Should_Return_200";

        // Act
        var request = new GenerateTestScenarioRequest
        {
            ClassName = className,
            MethodName = methodName
        };

        // Assert
        request.ClassName.Should().Be(className);
        request.MethodName.Should().Be(methodName);
    }
}
