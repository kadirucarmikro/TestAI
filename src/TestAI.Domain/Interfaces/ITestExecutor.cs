using TestAI.Domain.Entities;

namespace TestAI.Domain.Interfaces;

public interface ITestExecutor
{
    Task<TestResult> ExecuteAsync(TestScenario scenario, CancellationToken cancellationToken = default);
}

