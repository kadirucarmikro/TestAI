using System.Text;
using TestAI.Domain.Entities;
using TestAI.Domain.Enums;
using TestAI.Domain.Interfaces;

namespace TestAI.Infrastructure.Generators;

public class TestFrameworkGenerator : ITestFrameworkGenerator
{
    private readonly Dictionary<TestFramework, ITestFrameworkGenerator> _generators;

    public TestFrameworkGenerator()
    {
        _generators = new Dictionary<TestFramework, ITestFrameworkGenerator>
        {
            { TestFramework.xUnit, new XUnitGenerator() },
            { TestFramework.NUnit, new NUnitGenerator() },
            { TestFramework.MSTest, new MSTestGenerator() }
        };
    }

    public string GenerateTestCode(TestScenario scenario, TestFramework framework)
    {
        if (_generators.TryGetValue(framework, out var generator))
        {
            return generator.GenerateTestCode(scenario, framework);
        }

        throw new NotSupportedException($"Test framework {framework} is not supported");
    }

    public bool SupportsFramework(TestFramework framework)
    {
        return _generators.ContainsKey(framework);
    }
}

internal class XUnitGenerator : ITestFrameworkGenerator
{
    public string GenerateTestCode(TestScenario scenario, TestFramework framework)
    {
        var sb = new StringBuilder();
        var className = scenario.ClassName ?? "ApiTests";
        var namespaceName = "TestAI.GeneratedTests";

        sb.AppendLine($"using System;");
        sb.AppendLine($"using System.Net.Http;");
        sb.AppendLine($"using System.Text;");
        sb.AppendLine($"using System.Text.Json;");
        sb.AppendLine($"using System.Threading.Tasks;");
        sb.AppendLine($"using Xunit;");
        sb.AppendLine();
        sb.AppendLine($"namespace {namespaceName};");
        sb.AppendLine();
        sb.AppendLine($"public class {className}");
        sb.AppendLine("{");
        sb.AppendLine($"    private readonly HttpClient _httpClient;");
        sb.AppendLine();
        sb.AppendLine($"    public {className}()");
        sb.AppendLine("    {");
        sb.AppendLine($"        _httpClient = new HttpClient();");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine($"    [Fact]");
        sb.AppendLine($"    public async Task {scenario.MethodName ?? "TestApiCall"}()");
        sb.AppendLine("    {");
        sb.AppendLine($"        // Arrange");
        sb.AppendLine($"        var endpoint = \"{scenario.ApiEndpoint}\";");
        
        if (!string.IsNullOrEmpty(scenario.RequestBody))
        {
            sb.AppendLine($"        var requestBody = {FormatJsonString(scenario.RequestBody)};");
        }

        sb.AppendLine();
        sb.AppendLine("        // Act");
        if (scenario.HttpMethod.ToUpper() == "GET")
        {
            sb.AppendLine($"        var response = await _httpClient.GetAsync(endpoint);");
        }
        else
        {
            sb.AppendLine($"        var request = new HttpRequestMessage(HttpMethod.{scenario.HttpMethod.ToUpper()}, endpoint);");
            if (!string.IsNullOrEmpty(scenario.RequestBody))
            {
                sb.AppendLine($"        request.Content = new StringContent(requestBody, Encoding.UTF8, \"application/json\");");
            }
            sb.AppendLine($"        var response = await _httpClient.SendAsync(request);");
        }

        sb.AppendLine();
        sb.AppendLine("        // Assert");
        sb.AppendLine("        Assert.True(response.IsSuccessStatusCode);");
        sb.AppendLine("        var content = await response.Content.ReadAsStringAsync();");
        sb.AppendLine("        Assert.NotNull(content);");
        sb.AppendLine("    }");
        sb.AppendLine("}");

        return sb.ToString();
    }

    public bool SupportsFramework(TestFramework framework) => framework == TestFramework.xUnit;

    private string FormatJsonString(string json)
    {
        return $"@\"{json.Replace("\"", "\"\"")}\"";
    }
}

internal class NUnitGenerator : ITestFrameworkGenerator
{
    public string GenerateTestCode(TestScenario scenario, TestFramework framework)
    {
        var sb = new StringBuilder();
        var className = scenario.ClassName ?? "ApiTests";
        var namespaceName = "TestAI.GeneratedTests";

        sb.AppendLine($"using System;");
        sb.AppendLine($"using System.Net.Http;");
        sb.AppendLine($"using System.Text;");
        sb.AppendLine($"using System.Threading.Tasks;");
        sb.AppendLine($"using NUnit.Framework;");
        sb.AppendLine();
        sb.AppendLine($"namespace {namespaceName};");
        sb.AppendLine();
        sb.AppendLine($"[TestFixture]");
        sb.AppendLine($"public class {className}");
        sb.AppendLine("{");
        sb.AppendLine($"    private HttpClient _httpClient;");
        sb.AppendLine();
        sb.AppendLine($"    [SetUp]");
        sb.AppendLine($"    public void SetUp()");
        sb.AppendLine("    {");
        sb.AppendLine($"        _httpClient = new HttpClient();");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine($"    [TearDown]");
        sb.AppendLine($"    public void TearDown()");
        sb.AppendLine("    {");
        sb.AppendLine($"        _httpClient?.Dispose();");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine($"    [Test]");
        sb.AppendLine($"    public async Task {scenario.MethodName ?? "TestApiCall"}()");
        sb.AppendLine("    {");
        sb.AppendLine($"        // Arrange");
        sb.AppendLine($"        var endpoint = \"{scenario.ApiEndpoint}\";");
        
        if (!string.IsNullOrEmpty(scenario.RequestBody))
        {
            sb.AppendLine($"        var requestBody = {FormatJsonString(scenario.RequestBody)};");
        }

        sb.AppendLine();
        sb.AppendLine("        // Act");
        if (scenario.HttpMethod.ToUpper() == "GET")
        {
            sb.AppendLine($"        var response = await _httpClient.GetAsync(endpoint);");
        }
        else
        {
            sb.AppendLine($"        var request = new HttpRequestMessage(HttpMethod.{scenario.HttpMethod.ToUpper()}, endpoint);");
            if (!string.IsNullOrEmpty(scenario.RequestBody))
            {
                sb.AppendLine($"        request.Content = new StringContent(requestBody, Encoding.UTF8, \"application/json\");");
            }
            sb.AppendLine($"        var response = await _httpClient.SendAsync(request);");
        }

        sb.AppendLine();
        sb.AppendLine("        // Assert");
        sb.AppendLine("        Assert.That(response.IsSuccessStatusCode, Is.True);");
        sb.AppendLine("        var content = await response.Content.ReadAsStringAsync();");
        sb.AppendLine("        Assert.That(content, Is.Not.Null);");
        sb.AppendLine("    }");
        sb.AppendLine("}");

        return sb.ToString();
    }

    public bool SupportsFramework(TestFramework framework) => framework == TestFramework.NUnit;

    private string FormatJsonString(string json)
    {
        return $"@\"{json.Replace("\"", "\"\"")}\"";
    }
}

internal class MSTestGenerator : ITestFrameworkGenerator
{
    public string GenerateTestCode(TestScenario scenario, TestFramework framework)
    {
        var sb = new StringBuilder();
        var className = scenario.ClassName ?? "ApiTests";
        var namespaceName = "TestAI.GeneratedTests";

        sb.AppendLine($"using System;");
        sb.AppendLine($"using System.Net.Http;");
        sb.AppendLine($"using System.Text;");
        sb.AppendLine($"using System.Threading.Tasks;");
        sb.AppendLine($"using Microsoft.VisualStudio.TestTools.UnitTesting;");
        sb.AppendLine();
        sb.AppendLine($"namespace {namespaceName};");
        sb.AppendLine();
        sb.AppendLine($"[TestClass]");
        sb.AppendLine($"public class {className}");
        sb.AppendLine("{");
        sb.AppendLine($"    private HttpClient _httpClient;");
        sb.AppendLine();
        sb.AppendLine($"    [TestInitialize]");
        sb.AppendLine($"    public void TestInitialize()");
        sb.AppendLine("    {");
        sb.AppendLine($"        _httpClient = new HttpClient();");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine($"    [TestCleanup]");
        sb.AppendLine($"    public void TestCleanup()");
        sb.AppendLine("    {");
        sb.AppendLine($"        _httpClient?.Dispose();");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine($"    [TestMethod]");
        sb.AppendLine($"    public async Task {scenario.MethodName ?? "TestApiCall"}()");
        sb.AppendLine("    {");
        sb.AppendLine($"        // Arrange");
        sb.AppendLine($"        var endpoint = \"{scenario.ApiEndpoint}\";");
        
        if (!string.IsNullOrEmpty(scenario.RequestBody))
        {
            sb.AppendLine($"        var requestBody = {FormatJsonString(scenario.RequestBody)};");
        }

        sb.AppendLine();
        sb.AppendLine("        // Act");
        if (scenario.HttpMethod.ToUpper() == "GET")
        {
            sb.AppendLine($"        var response = await _httpClient.GetAsync(endpoint);");
        }
        else
        {
            sb.AppendLine($"        var request = new HttpRequestMessage(HttpMethod.{scenario.HttpMethod.ToUpper()}, endpoint);");
            if (!string.IsNullOrEmpty(scenario.RequestBody))
            {
                sb.AppendLine($"        request.Content = new StringContent(requestBody, Encoding.UTF8, \"application/json\");");
            }
            sb.AppendLine($"        var response = await _httpClient.SendAsync(request);");
        }

        sb.AppendLine();
        sb.AppendLine("        // Assert");
        sb.AppendLine("        Assert.IsTrue(response.IsSuccessStatusCode);");
        sb.AppendLine("        var content = await response.Content.ReadAsStringAsync();");
        sb.AppendLine("        Assert.IsNotNull(content);");
        sb.AppendLine("    }");
        sb.AppendLine("}");

        return sb.ToString();
    }

    public bool SupportsFramework(TestFramework framework) => framework == TestFramework.MSTest;

    private string FormatJsonString(string json)
    {
        return $"@\"{json.Replace("\"", "\"\"")}\"";
    }
}

