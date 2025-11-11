using System.Text.Json;
using TestAI.Domain.Entities;
using TestAI.Domain.Enums;

namespace TestAI.Infrastructure.Templates;

public class TestTemplateRepository
{
    private static readonly List<TestTemplate> DefaultTemplates = new()
    {
        new TestTemplate
        {
            Name = "REST_GET",
            Description = "REST API GET request template",
            ApiType = ApiType.Rest,
            Framework = TestFramework.xUnit,
            HttpMethod = "GET",
            DefaultEndpoint = "https://api.example.com/resource",
            PromptTemplate = "Generate a test for a REST API GET endpoint that retrieves a resource by ID."
        },
        new TestTemplate
        {
            Name = "REST_POST",
            Description = "REST API POST request template",
            ApiType = ApiType.Rest,
            Framework = TestFramework.xUnit,
            HttpMethod = "POST",
            DefaultEndpoint = "https://api.example.com/resource",
            DefaultRequestBody = "{\"name\": \"value\"}",
            PromptTemplate = "Generate a test for a REST API POST endpoint that creates a new resource."
        },
        new TestTemplate
        {
            Name = "REST_PUT",
            Description = "REST API PUT request template",
            ApiType = ApiType.Rest,
            Framework = TestFramework.xUnit,
            HttpMethod = "PUT",
            DefaultEndpoint = "https://api.example.com/resource/{id}",
            DefaultRequestBody = "{\"name\": \"updated_value\"}",
            PromptTemplate = "Generate a test for a REST API PUT endpoint that updates an existing resource."
        },
        new TestTemplate
        {
            Name = "REST_DELETE",
            Description = "REST API DELETE request template",
            ApiType = ApiType.Rest,
            Framework = TestFramework.xUnit,
            HttpMethod = "DELETE",
            DefaultEndpoint = "https://api.example.com/resource/{id}",
            PromptTemplate = "Generate a test for a REST API DELETE endpoint that removes a resource."
        },
        new TestTemplate
        {
            Name = "SOAP_BASIC",
            Description = "Basic SOAP API template",
            ApiType = ApiType.Soap,
            Framework = TestFramework.xUnit,
            HttpMethod = "POST",
            DefaultEndpoint = "https://api.example.com/soap",
            DefaultRequestBody = "<soap:Envelope><soap:Body><MethodName/></soap:Body></soap:Envelope>",
            PromptTemplate = "Generate a test for a SOAP API endpoint."
        }
    };

    public List<TestTemplate> GetAllTemplates()
    {
        return DefaultTemplates.ToList();
    }

    public TestTemplate? GetTemplate(string name)
    {
        return DefaultTemplates.FirstOrDefault(t => 
            t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }
}

