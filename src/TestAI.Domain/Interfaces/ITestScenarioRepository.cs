using TestAI.Domain.Entities;
using DomainTestResult = TestAI.Domain.Entities.TestResult;

namespace TestAI.Domain.Interfaces;

public interface ITestScenarioRepository
{
    Task<List<TestScenario>> GetAllAsync();
    Task<TestScenario?> GetByIdAsync(Guid id);
    Task SaveAsync(TestScenario scenario);
    Task<bool> DeleteAsync(Guid id);
    Task SaveTestResultAsync(DomainTestResult result);
    Task<List<DomainTestResult>> GetTestResultsAsync(Guid? scenarioId = null);
}

