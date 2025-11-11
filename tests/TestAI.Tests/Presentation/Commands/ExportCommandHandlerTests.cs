using FluentAssertions;
using Moq;
using System.Text.Json;
using TestAI.Domain.Entities;
using TestAI.Domain.Interfaces;
using TestAI.Presentation.Commands;
using Xunit;

namespace TestAI.Tests.Presentation.Commands;

public class ExportCommandHandlerTests
{
    private readonly Mock<ITestScenarioRepository> _mockRepository;
    private readonly ExportCommandHandler _handler;
    private readonly string _testFilePath;

    public ExportCommandHandlerTests()
    {
        _mockRepository = new Mock<ITestScenarioRepository>();
        _handler = new ExportCommandHandler(_mockRepository.Object);
        _testFilePath = Path.Combine(Path.GetTempPath(), $"test_export_{Guid.NewGuid()}.json");
    }

    [Fact]
    public async Task ExecuteAsync_Should_Export_Scenarios_To_File()
    {
        // Arrange
        var scenarios = new List<TestScenario>
        {
            new TestScenario { Id = Guid.NewGuid(), Name = "Test1", ApiEndpoint = "https://api.example.com/test1" },
            new TestScenario { Id = Guid.NewGuid(), Name = "Test2", ApiEndpoint = "https://api.example.com/test2" }
        };

        _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(scenarios);

        try
        {
            // Act
            await _handler.ExecuteAsync(new[] { "--file", _testFilePath });

            // Assert
            _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
            File.Exists(_testFilePath).Should().BeTrue();

            var exportedJson = await File.ReadAllTextAsync(_testFilePath);
            var exportedScenarios = JsonSerializer.Deserialize<List<TestScenario>>(exportedJson, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            exportedScenarios.Should().NotBeNull();
            exportedScenarios!.Count.Should().Be(2);
        }
        finally
        {
            if (File.Exists(_testFilePath))
            {
                File.Delete(_testFilePath);
            }
        }
    }

    [Fact]
    public async Task ExecuteAsync_Should_Throw_When_File_Not_Provided()
    {
        // Arrange & Act
        var act = async () => await _handler.ExecuteAsync(Array.Empty<string>());

        // Assert
        await act.Should().ThrowAsync<ArgumentException>();
    }
}

