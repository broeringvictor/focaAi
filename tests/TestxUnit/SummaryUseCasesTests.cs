using FocaAi.Application.StudyContext.FlashCard.Default.Summary;
using FocaAi.Application.StudyContext.FlashCard.Default.Summary.Contracts;
using Microsoft.Extensions.Logging;
using Moq;
using Handler = FocaAi.Application.StudyContext.Deck.GetNextQuestionBySubject.Handler;

namespace TestxUnit;

public class SummaryUseCasesTests
{
    [Fact]
    public async Task SummaryHandler_HappyPath_Returns200AndItems()
    {
        // Arrange
        var repo = new Mock<IRepository>();
        var items = new List<ResponseItem>
        {
            new(1, 5, DateTime.UtcNow.AddMinutes(-10)),
            new(2, 2, DateTime.UtcNow.AddMinutes(-5))
        };
        repo.Setup(r => r.GetSummaryAsync(42, It.IsAny<CancellationToken>()))
            .ReturnsAsync(items);
        var handler = new Handler(repo.Object, new Mock<ILogger<Handler>>().Object);
        var request = new Command(42);

        // Act
        var response = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.True(response.IsSuccess);
        Assert.Equal(200, response.StatusCode);
        Assert.NotNull(response.Data);
        Assert.Equal(2, response.Data!.Count);
        Assert.Null(response.ErrorCode);
    }

    [Fact]
    public async Task SummaryHandler_MigrationMissing_ReturnsMigrationRequired()
    {
        // Arrange
        var repo = new Mock<IRepository>();
        repo.Setup(r => r.GetSummaryAsync(1, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Invalid column name 'CreatedAt'"));
        var handler = new Handler(repo.Object, new Mock<ILogger<Handler>>().Object);
        var request = new Command(1);

        // Act
        var response = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.False(response.IsSuccess);
        Assert.Equal(500, response.StatusCode);
        Assert.Equal("MIGRATION_REQUIRED", response.ErrorCode);
        Assert.Contains("Migração pendente", response.Message, StringComparison.OrdinalIgnoreCase);
    }
}