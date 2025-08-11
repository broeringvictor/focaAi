using System;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Xunit;

namespace TestxUnit;

public class FlashCardUseCasesTests
{
    // Helpers
    private static FocaAi.Domain.IdentityContext.Entities.User MakeUser(Guid? id = null)
    {
        var user = new FocaAi.Domain.IdentityContext.Entities.User(
            "John Doe",
            new FocaAi.Domain.IdentityContext.ValueObjects.Email("john@doe.com"),
            new FocaAi.Domain.IdentityContext.ValueObjects.Password("secret123")
        );
        return user;
    }

    private static FocaAi.Domain.StudyContext.Entities.FlashCard MakeCard()
    {
        var user = MakeUser();
        return new FocaAi.Domain.StudyContext.Entities.FlashCard(user, "Initial markdown");
    }

    // CreateFlashCard
    [Fact]
    public async Task CreateFlashCard_HappyPath_Returns201AndData()
    {
        var repo = new Mock<FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.Contracts.IRepository>();
        var userId = Guid.NewGuid();
        repo.Setup(r => r.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(MakeUser());
        repo.Setup(r => r.SaveAsync(It.IsAny<FocaAi.Domain.StudyContext.Entities.FlashCard>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.Handler(repo.Object);
        var dto = new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.CreateFlashCardDto
        {
            UserId = userId,
            Statement = "# Title\nContent"
        };
        var response = await handler.Handle(
            new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.Request(dto),
            CancellationToken.None);

        Assert.True(response.IsSuccess);
        Assert.Equal(201, response.StatusCode);
        Assert.NotNull(response.Data);
        Assert.Equal(dto.Statement, response.Data!.Statement);
        repo.Verify(r => r.SaveAsync(It.IsAny<FocaAi.Domain.StudyContext.Entities.FlashCard>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateFlashCard_UserNotFound_Returns404()
    {
        var repo = new Mock<FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.Contracts.IRepository>();
        var userId = Guid.NewGuid();
        repo.Setup(r => r.GetUserByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync((FocaAi.Domain.IdentityContext.Entities.User?)null);

        var handler = new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.Handler(repo.Object);
        var dto = new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.CreateFlashCardDto
        {
            UserId = userId,
            Statement = "text"
        };
        var response = await handler.Handle(
            new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.Request(dto),
            CancellationToken.None);

        Assert.False(response.IsSuccess);
        Assert.Equal(404, response.StatusCode);
    }

    [Fact]
    public async Task CreateFlashCard_InvalidStatement_Returns400()
    {
        var repo = new Mock<FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.Contracts.IRepository>();
        var userId = Guid.NewGuid();
        repo.Setup(r => r.GetUserByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(MakeUser());

        var handler = new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.Handler(repo.Object);
        var dto = new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.CreateFlashCardDto
        {
            UserId = userId,
            Statement = "   "
        };
        var response = await handler.Handle(
            new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.Request(dto),
            CancellationToken.None);

        Assert.False(response.IsSuccess);
        Assert.Equal(400, response.StatusCode);
    }

    [Fact]
    public async Task CreateFlashCard_SaveFailure_Returns500()
    {
        var repo = new Mock<FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.Contracts.IRepository>();
        var userId = Guid.NewGuid();
        repo.Setup(r => r.GetUserByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(MakeUser());
        repo.Setup(r => r.SaveAsync(It.IsAny<FocaAi.Domain.StudyContext.Entities.FlashCard>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("db error"));

        var handler = new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.Handler(repo.Object);
        var dto = new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.CreateFlashCardDto
        {
            UserId = userId,
            Statement = "text"
        };
        var response = await handler.Handle(
            new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.Request(dto),
            CancellationToken.None);

        Assert.False(response.IsSuccess);
        Assert.Equal(500, response.StatusCode);
    }

    // UpdateFlashCard
    [Fact]
    public async Task UpdateFlashCard_HappyPath_Returns200()
    {
        var repo = new Mock<FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.Contracts.IRepository>();
        var card = MakeCard();
        repo.Setup(r => r.GetByIdAsync(card.Id, It.IsAny<CancellationToken>())).ReturnsAsync(card);
        repo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var handler = new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.Handler(repo.Object);
        var dto = new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.UpdateFlashCardDto
        {
            Id = card.Id,
            Statement = "Updated content"
        };
        var response = await handler.Handle(
            new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.Request(dto),
            CancellationToken.None);

        Assert.True(response.IsSuccess);
        Assert.Equal(200, response.StatusCode);
        Assert.Equal("Updated content", card.Statement);
        repo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateFlashCard_NotFound_Returns404()
    {
        var repo = new Mock<FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.Contracts.IRepository>();
        var id = Guid.NewGuid();
        repo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync((FocaAi.Domain.StudyContext.Entities.FlashCard?)null);

        var handler = new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.Handler(repo.Object);
        var dto = new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.UpdateFlashCardDto
        {
            Id = id,
            Statement = "Updated content"
        };
        var response = await handler.Handle(
            new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.Request(dto),
            CancellationToken.None);

        Assert.False(response.IsSuccess);
        Assert.Equal(404, response.StatusCode);
    }

    [Fact]
    public async Task UpdateFlashCard_InvalidStatement_Returns400()
    {
        var repo = new Mock<FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.Contracts.IRepository>();
        var card = MakeCard();
        repo.Setup(r => r.GetByIdAsync(card.Id, It.IsAny<CancellationToken>())).ReturnsAsync(card);

        var handler = new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.Handler(repo.Object);
        var dto = new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.UpdateFlashCardDto
        {
            Id = card.Id,
            Statement = "  "
        };
        var response = await handler.Handle(
            new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.Request(dto),
            CancellationToken.None);

        Assert.False(response.IsSuccess);
        Assert.Equal(400, response.StatusCode);
    }

    [Fact]
    public async Task UpdateFlashCard_SaveFailure_Returns500()
    {
        var repo = new Mock<FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.Contracts.IRepository>();
        var card = MakeCard();
        repo.Setup(r => r.GetByIdAsync(card.Id, It.IsAny<CancellationToken>())).ReturnsAsync(card);
        repo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new Exception("db error"));

        var handler = new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.Handler(repo.Object);
        var dto = new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.UpdateFlashCardDto
        {
            Id = card.Id,
            Statement = "Updated content"
        };
        var response = await handler.Handle(
            new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.Request(dto),
            CancellationToken.None);

        Assert.False(response.IsSuccess);
        Assert.Equal(500, response.StatusCode);
    }

    // DeleteFlashCard
    [Fact]
    public async Task DeleteFlashCard_HappyPath_Returns200()
    {
        var repo = new Mock<FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.DeleteFlashCard.Contracts.IRepository>();
        var card = MakeCard();
        repo.Setup(r => r.GetByIdAsync(card.Id, It.IsAny<CancellationToken>())).ReturnsAsync(card);
        repo.Setup(r => r.DeleteAsync(card, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var handler = new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.DeleteFlashCard.Handler(repo.Object);
        var response = await handler.Handle(
            new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.DeleteFlashCard.Request(card.Id),
            CancellationToken.None);

        Assert.True(response.IsSuccess);
        Assert.Equal(200, response.StatusCode);
        repo.Verify(r => r.DeleteAsync(card, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteFlashCard_NotFound_Returns404()
    {
        var repo = new Mock<FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.DeleteFlashCard.Contracts.IRepository>();
        var id = Guid.NewGuid();
        repo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync((FocaAi.Domain.StudyContext.Entities.FlashCard?)null);

        var handler = new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.DeleteFlashCard.Handler(repo.Object);
        var response = await handler.Handle(
            new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.DeleteFlashCard.Request(id),
            CancellationToken.None);

        Assert.False(response.IsSuccess);
        Assert.Equal(404, response.StatusCode);
    }

    [Fact]
    public async Task DeleteFlashCard_DeleteFailure_Returns500()
    {
        var repo = new Mock<FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.DeleteFlashCard.Contracts.IRepository>();
        var card = MakeCard();
        repo.Setup(r => r.GetByIdAsync(card.Id, It.IsAny<CancellationToken>())).ReturnsAsync(card);
        repo.Setup(r => r.DeleteAsync(card, It.IsAny<CancellationToken>())).ThrowsAsync(new Exception("db error"));

        var handler = new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.DeleteFlashCard.Handler(repo.Object);
        var response = await handler.Handle(
            new FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.DeleteFlashCard.Request(card.Id),
            CancellationToken.None);

        Assert.False(response.IsSuccess);
        Assert.Equal(500, response.StatusCode);
    }
}
