using FocaAi.Domain.StudyContext.UseCases.FlashCard.CreateFlashCard;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.CreateFlashCard.Contracts;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard;
using Moq;
using Xunit;
using Handler = FocaAi.Domain.StudyContext.UseCases.FlashCard.CreateFlashCard.Handler;
using Request = FocaAi.Domain.StudyContext.UseCases.FlashCard.CreateFlashCard.Request;

namespace TestxUnit;

public class FlashCardUseCasesTests
{
    // Helpers (sem alterações)
    private static FocaAi.Domain.IdentityContext.Entities.ExtendIdentityUser MakeUser(long id = 1)
    {
        var user = new FocaAi.Domain.IdentityContext.Entities.ExtendIdentityUser
        {
            Id = id,
            Email = "john@doe.com",
            UserName = "john@doe.com"
        };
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
        var repo = new Mock<IRepository>();
        var userId = 42L;
        repo.Setup(r => r.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(MakeUser(userId));
        repo.Setup(r => r.SaveAsync(It.IsAny<FocaAi.Domain.StudyContext.Entities.FlashCard>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = new Handler(repo.Object);
        
        // CORREÇÃO: O DTO agora contém apenas os dados do flashcard.
        var dto = new CreateFlashCardDto
        {
            Statement = "# Title\nContent"
        };

        var response = await handler.Handle(
            new Request(userId, dto),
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
        var repo = new Mock<IRepository>();
        var userId = 99L;
        repo.Setup(r => r.GetUserByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync((FocaAi.Domain.IdentityContext.Entities.ExtendIdentityUser?)null);

        var handler = new Handler(repo.Object);
        
        // CORREÇÃO: Ajuste na criação do DTO e do Request.
        var dto = new CreateFlashCardDto { Statement = "text" };

        
        var response = await handler.Handle(
            new Request(userId, dto),
            CancellationToken.None);

        Assert.False(response.IsSuccess);
        Assert.Equal(404, response.StatusCode);
    }

    [Fact]
    public async Task CreateFlashCard_InvalidStatement_Returns400()
    {
        var repo = new Mock<IRepository>();
        var userId = 5L;
        repo.Setup(r => r.GetUserByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(MakeUser(userId));

        var handler = new Handler(repo.Object);
        
        // CORREÇÃO: Ajuste na criação do DTO e do Request.
        var dto = new CreateFlashCardDto { Statement = "   " };

        var response = await handler.Handle(
            new Request(userId, dto),
            CancellationToken.None);

        Assert.False(response.IsSuccess);
        Assert.Equal(400, response.StatusCode);
    }

    [Fact]
    public async Task CreateFlashCard_SaveFailure_Returns500()
    {
        var repo = new Mock<IRepository>();
        var userId = 7L;
        repo.Setup(r => r.GetUserByIdAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(MakeUser(userId));
        repo.Setup(r => r.SaveAsync(It.IsAny<FocaAi.Domain.StudyContext.Entities.FlashCard>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("db error"));

        var handler = new Handler(repo.Object);

        // CORREÇÃO: Ajuste na criação do DTO e do Request.
        var dto = new CreateFlashCardDto { Statement = "text" };


        var response = await handler.Handle(
            new Request(userId, dto),
            CancellationToken.None);

        Assert.False(response.IsSuccess);
        Assert.Equal(500, response.StatusCode);
    }

    // UpdateFlashCard
    [Fact]
    public async Task UpdateFlashCard_HappyPath_Returns200()
    {
        var repo = new Mock<FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Contracts.IRepository>();
        var card = MakeCard();
        repo.Setup(r => r.GetByIdAsync(card.Id, It.IsAny<CancellationToken>())).ReturnsAsync(card);
        repo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var handler = new FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Handler(repo.Object);
        var dto = new UpdateFlashCardDto
        {
            Id = card.Id,
            Statement = "Updated content"
        };
        var response = await handler.Handle(
            new FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Request(dto),
            CancellationToken.None);

        Assert.True(response.IsSuccess);
        Assert.Equal(200, response.StatusCode);
        Assert.Equal("Updated content", card.Statement);
        repo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateFlashCard_NotFound_Returns404()
    {
        var repo = new Mock<FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Contracts.IRepository>();
        var id = Guid.NewGuid();
        repo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync((FocaAi.Domain.StudyContext.Entities.FlashCard?)null);

        var handler = new FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Handler(repo.Object);
        var dto = new UpdateFlashCardDto
        {
            Id = id,
            Statement = "Updated content"
        };
        var response = await handler.Handle(
            new FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Request(dto),
            CancellationToken.None);

        Assert.False(response.IsSuccess);
        Assert.Equal(404, response.StatusCode);
    }

    [Fact]
    public async Task UpdateFlashCard_InvalidStatement_Returns400()
    {
        var repo = new Mock<FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Contracts.IRepository>();
        var card = MakeCard();
        repo.Setup(r => r.GetByIdAsync(card.Id, It.IsAny<CancellationToken>())).ReturnsAsync(card);

        var handler = new FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Handler(repo.Object);
        var dto = new UpdateFlashCardDto
        {
            Id = card.Id,
            Statement = "  "
        };
        var response = await handler.Handle(
            new FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Request(dto),
            CancellationToken.None);

        Assert.False(response.IsSuccess);
        Assert.Equal(400, response.StatusCode);
    }

    [Fact]
    public async Task UpdateFlashCard_SaveFailure_Returns500()
    {
        var repo = new Mock<FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Contracts.IRepository>();
        var card = MakeCard();
        repo.Setup(r => r.GetByIdAsync(card.Id, It.IsAny<CancellationToken>())).ReturnsAsync(card);
        repo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new Exception("db error"));

        var handler = new FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Handler(repo.Object);
        var dto = new UpdateFlashCardDto
        {
            Id = card.Id,
            Statement = "Updated content"
        };
        var response = await handler.Handle(
            new FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Request(dto),
            CancellationToken.None);

        Assert.False(response.IsSuccess);
        Assert.Equal(500, response.StatusCode);
    }

    // DeleteFlashCard
    [Fact]
    public async Task DeleteFlashCard_HappyPath_Returns200()
    {
        var repo = new Mock<FocaAi.Domain.StudyContext.UseCases.FlashCard.DeleteFlashCard.Contracts.IRepository>();
        var card = MakeCard();
        var id = 123L;
        repo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(card);
        repo.Setup(r => r.DeleteAsync(card, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var handler = new FocaAi.Domain.StudyContext.UseCases.FlashCard.DeleteFlashCard.Handler(repo.Object);
        var response = await handler.Handle(
            new FocaAi.Domain.StudyContext.UseCases.FlashCard.DeleteFlashCard.Request(id),
            CancellationToken.None);

        Assert.True(response.IsSuccess);
        Assert.Equal(200, response.StatusCode);
        repo.Verify(r => r.DeleteAsync(card, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteFlashCard_NotFound_Returns404()
    {
        var repo = new Mock<FocaAi.Domain.StudyContext.UseCases.FlashCard.DeleteFlashCard.Contracts.IRepository>();
        var id = 456L;
        repo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync((FocaAi.Domain.StudyContext.Entities.FlashCard?)null);

        var handler = new FocaAi.Domain.StudyContext.UseCases.FlashCard.DeleteFlashCard.Handler(repo.Object);
        var response = await handler.Handle(
            new FocaAi.Domain.StudyContext.UseCases.FlashCard.DeleteFlashCard.Request(id),
            CancellationToken.None);

        Assert.False(response.IsSuccess);
        Assert.Equal(404, response.StatusCode);
    }

    [Fact]
    public async Task DeleteFlashCard_DeleteFailure_Returns500()
    {
        var repo = new Mock<FocaAi.Domain.StudyContext.UseCases.FlashCard.DeleteFlashCard.Contracts.IRepository>();
        var card = MakeCard();
        var id = 789L;
        repo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(card);
        repo.Setup(r => r.DeleteAsync(card, It.IsAny<CancellationToken>())).ThrowsAsync(new Exception("db error"));

        var handler = new FocaAi.Domain.StudyContext.UseCases.FlashCard.DeleteFlashCard.Handler(repo.Object);
        var response = await handler.Handle(
            new FocaAi.Domain.StudyContext.UseCases.FlashCard.DeleteFlashCard.Request(id),
            CancellationToken.None);

        Assert.False(response.IsSuccess);
        Assert.Equal(500, response.StatusCode);
    }
}
