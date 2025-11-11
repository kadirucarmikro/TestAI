namespace TestAI.Presentation.Commands;

public interface ICommandHandler
{
    Task ExecuteAsync(string[] args);
}

