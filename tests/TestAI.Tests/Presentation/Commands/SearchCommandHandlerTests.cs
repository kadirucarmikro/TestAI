using FluentAssertions;
using Moq;
using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;
using TestAI.Presentation.Commands;
using Xunit;

namespace TestAI.Tests.Presentation.Commands;

public class SearchCommandHandlerTests
{
    private readonly Mock<ITestScenarioRepository> _mockRepository;
    private readonly SearchCommandHandler _handler;

    public SearchCommandHandlerTests()
    {
        _mockRepository = new Mock<ITestScenarioRepository>();
        _handler = new SearchCommandHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Search_By_Name()
    {
        // Arrange
        var scenarios = new List<TestScenario>
        {
            new TestScenario { Id = Guid.NewGuid(), Name = "UserTest", ApiEndpoint = "https://api.example.com/users" },
            new TestScenario { Id = Guid.NewGuid(), Name = "ProductTest", ApiEndpoint = "https://api.example.com/products" }
        };

        _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(scenarios);

        // Act
        await _handler.ExecuteAsync(new[] { "--name", "User" });

        // Assert
        _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_Should_Not_Throw_When_Name_Not_Provided()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<TestScenario>());

        // Act
        await _handler.ExecuteAsync(Array.Empty<string>());

        // Assert
        // Handler should not throw, just display a message
        _mockRepository.Verify(r => r.GetAllAsync(), Times.Never);
    }
}

