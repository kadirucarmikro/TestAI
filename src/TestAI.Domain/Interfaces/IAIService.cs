namespace TestAI.Domain.Interfaces;

public interface IAIService
{
    Task<string> GenerateTestCodeAsync(string prompt, CancellationToken cancellationToken = default);
    Task<string> AnalyzeTestResultsAsync(string testResults, CancellationToken cancellationToken = default);
    Task<string> UpdateTestCodeAsync(string existingCode, string changes, CancellationToken cancellationToken = default);
}

