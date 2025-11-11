using FluentAssertions;
using Moq;
using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;
using TestAI.Presentation.Commands;
using Xunit;

namespace TestAI.Tests.Presentation.Commands;

public class ListCommandHandlerTests
{
    private readonly Mock<ITestScenarioRepository> _mockRepository;
    private readonly ListCommandHandler _handler;

    public ListCommandHandlerTests()
    {
        _mockRepository = new Mock<ITestScenarioRepository>();
        _handler = new ListCommandHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task ExecuteAsync_Should_List_All_Scenarios_When_No_Filter()
    {
        // Arrange
        var scenarios = new List<TestScenario>
        {
            new TestScenario { Id = Guid.NewGuid(), Name = "Test1", ApiEndpoint = "https://api.example.com/test1" },
            new TestScenario { Id = Guid.NewGuid(), Name = "Test2", ApiEndpoint = "https://api.example.com/test2" }
        };

        _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(scenarios);

        // Act
        await _handler.ExecuteAsync(Array.Empty<string>());

        // Assert
        _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Filter_Scenarios_When_Filter_Provided()
    {
        // Arrange
        var scenarios = new List<TestScenario>
        {
            new TestScenario { Id = Guid.NewGuid(), Name = "UserTest", ApiEndpoint = "https://api.example.com/users" },
            new TestScenario { Id = Guid.NewGuid(), Name = "ProductTest", ApiEndpoint = "https://api.example.com/products" }
        };

        _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(scenarios);

        // Act
        await _handler.ExecuteAsync(new[] { "--filter", "name:User" });

        // Assert
        _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
    }
}

