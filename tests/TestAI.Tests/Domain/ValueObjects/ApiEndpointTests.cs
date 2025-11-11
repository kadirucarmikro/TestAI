using FluentAssertions;
using TestAI.Domain.Enums;
using TestAI.Domain.ValueObjects;

namespace TestAI.Tests.Domain.ValueObjects;

public class ApiEndpointTests
{
    [Fact]
    public void ApiEndpoint_Constructor_Should_Set_Url_And_Type()
    {
        // Arrange
        var url = "https://api.example.com/users";
        var type = ApiType.Rest;

        // Act
        var endpoint = new ApiEndpoint(url, type);

        // Assert
        endpoint.Url.Should().Be(url);
        endpoint.Type.Should().Be(type);
    }

    [Fact]
    public void ApiEndpoint_Should_Initialize_With_Default_Values()
    {
        // Arrange
        var url = "https://api.example.com";
        var type = ApiType.Rest;

        // Act
        var endpoint = new ApiEndpoint(url, type);

        // Assert
        endpoint.WsdlUrl.Should().BeNull();
        endpoint.ServiceName.Should().BeNull();
        endpoint.MethodName.Should().BeNull();
        endpoint.DefaultHeaders.Should().BeNull();
        endpoint.TimeoutSeconds.Should().BeNull();
    }

    [Fact]
    public void ApiEndpoint_Should_Support_Rest_Type()
    {
        // Arrange
        var url = "https://api.example.com/users";

        // Act
        var endpoint = new ApiEndpoint(url, ApiType.Rest);

        // Assert
        endpoint.Type.Should().Be(ApiType.Rest);
        endpoint.Url.Should().Be(url);
    }

    [Fact]
    public void ApiEndpoint_Should_Support_Soap_Type()
    {
        // Arrange
        var url = "https://api.example.com/Service.asmx";
        var wsdlUrl = "https://api.example.com/Service.asmx?wsdl";
        var serviceName = "UserService";
        var methodName = "GetUser";

        // Act
        var endpoint = new ApiEndpoint(url, ApiType.Soap)
        {
            WsdlUrl = wsdlUrl,
            ServiceName = serviceName,
            MethodName = methodName
        };

        // Assert
        endpoint.Type.Should().Be(ApiType.Soap);
        endpoint.WsdlUrl.Should().Be(wsdlUrl);
        endpoint.ServiceName.Should().Be(serviceName);
        endpoint.MethodName.Should().Be(methodName);
    }

    [Fact]
    public void ApiEndpoint_Should_Support_DefaultHeaders()
    {
        // Arrange
        var headers = new Dictionary<string, string>
        {
            { "Authorization", "Bearer token123" },
            { "Content-Type", "application/json" }
        };

        // Act
        var endpoint = new ApiEndpoint("https://api.example.com", ApiType.Rest)
        {
            DefaultHeaders = headers
        };

        // Assert
        endpoint.DefaultHeaders.Should().BeEquivalentTo(headers);
    }

    [Fact]
    public void ApiEndpoint_Should_Support_Timeout()
    {
        // Arrange
        var timeout = 30;

        // Act
        var endpoint = new ApiEndpoint("https://api.example.com", ApiType.Rest)
        {
            TimeoutSeconds = timeout
        };

        // Assert
        endpoint.TimeoutSeconds.Should().Be(timeout);
    }

    [Fact]
    public void ApiEndpoint_Should_Support_All_Properties()
    {
        // Arrange
        var url = "https://api.example.com/soap";
        var wsdlUrl = "https://api.example.com/soap?wsdl";
        var serviceName = "DataService";
        var methodName = "GetData";
        var headers = new Dictionary<string, string> { { "SOAPAction", "GetData" } };
        var timeout = 60;

        // Act
        var endpoint = new ApiEndpoint(url, ApiType.Soap)
        {
            WsdlUrl = wsdlUrl,
            ServiceName = serviceName,
            MethodName = methodName,
            DefaultHeaders = headers,
            TimeoutSeconds = timeout
        };

        // Assert
        endpoint.Url.Should().Be(url);
        endpoint.Type.Should().Be(ApiType.Soap);
        endpoint.WsdlUrl.Should().Be(wsdlUrl);
        endpoint.ServiceName.Should().Be(serviceName);
        endpoint.MethodName.Should().Be(methodName);
        endpoint.DefaultHeaders.Should().BeEquivalentTo(headers);
        endpoint.TimeoutSeconds.Should().Be(timeout);
    }
}
