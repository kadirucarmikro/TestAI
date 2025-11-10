using TestAI.Domain.Entities;

namespace TestAI.Domain.Interfaces;

public interface ITestResultAnalyzer
{
    Task<string> AnalyzeAsync(IEnumerable<TestResult> results, CancellationToken cancellationToken = default);
}

