using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.Summary;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.Summary.Contracts;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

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
            new(SubjectsId: 1, Count: 5, LastModifiedUtc: DateTime.UtcNow.AddMinutes(-10)),
            new(SubjectsId: 2, Count: 2, LastModifiedUtc: DateTime.UtcNow.AddMinutes(-5))
        };
        repo.Setup(r => r.GetSummaryAsync(42, It.IsAny<CancellationToken>()))
            .ReturnsAsync(items);
        var handler = new Handler(repo.Object, new Mock<ILogger<Handler>>().Object);
        var request = new Request(42);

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
        var request = new Request(1);

        // Act
        var response = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.False(response.IsSuccess);
        Assert.Equal(500, response.StatusCode);
        Assert.Equal("MIGRATION_REQUIRED", response.ErrorCode);
        Assert.Contains("Migração pendente", response.Message, StringComparison.OrdinalIgnoreCase);
    }
}
