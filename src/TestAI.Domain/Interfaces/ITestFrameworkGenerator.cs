using TestAI.Domain.Entities;
using TestAI.Domain.Enums;

namespace TestAI.Domain.Interfaces;

public interface ITestFrameworkGenerator
{
    string GenerateTestCode(TestScenario scenario, TestFramework framework);
    bool SupportsFramework(TestFramework framework);
}

