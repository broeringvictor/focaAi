using System.Security.Cryptography;
using System.Text;
using FocaAi.Application.StudyContext.FlashCard.Default.CreateFlashCard.Contracts;
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Enums;
using Moq;
using AutoSaveFlashCard_Handler = FocaAi.Application.StudyContext.FlashCard.AutoSaveFlashCard.Handler;
using AutoSaveFlashCard_Request = FocaAi.Application.StudyContext.FlashCard.AutoSaveFlashCard.Request;

// Using para o Use Case de AutoSaveFlashCard
using AutoSaveFlashCardUseCase = FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard;
using CreateFlashCardDto = FocaAi.Application.StudyContext.FlashCard.Default.CreateFlashCard.CreateFlashCardDto;
using DeleteFlashCard_Handler = FocaAi.Application.StudyContext.FlashCard.Default.DeleteFlashCard.Handler;
using DeleteFlashCard_Request = FocaAi.Application.StudyContext.FlashCard.Default.DeleteFlashCard.Request;


using Handler = FocaAi.Application.StudyContext.FlashCard.Default.CreateFlashCard.Handler;
using Request = FocaAi.Application.StudyContext.FlashCard.Default.CreateFlashCard.Request;


namespace TestxUnit;

public class FlashCardUseCasesTests
{
    #region CreateFlashCard Tests (sem alterações)

    [Fact]
    public async Task CreateFlashCard_HappyPath_Returns201AndData()
    {
        var repo = new Mock<IRepository>();
        var userId = 42L;
        repo.Setup(r => r.GetUserByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(MakeUser(userId));
        repo.Setup(r => r.SaveAsync(It.IsAny<FlashCard>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = new Handler(repo.Object);
        var dto = new CreateFlashCardDto
        {
            Title = "Meu Card",
            Statement = "# Title\nContent",
            SubjectsId = LawSubject.DIREITO_CIVIL
        };

        var response = await handler.Handle(
            new Request(userId, dto),
            CancellationToken.None);

        Assert.True(response.IsSuccess);
        Assert.Equal(201, response.StatusCode);
    }

    #endregion

    #region DeleteFlashCard Tests (sem alterações)

    [Fact]
    public async Task DeleteFlashCard_HappyPath_Returns200()
    {
        var repo = new Mock<FocaAi.Application.StudyContext.FlashCard.Default.DeleteFlashCard.Contracts.IRepository>();
        var card = MakeCard();
        var id = card.Id;
        repo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(card);
        repo.Setup(r => r.DeleteAsync(card, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var handler = new DeleteFlashCard_Handler(repo.Object);
        var response = await handler.Handle(
            new DeleteFlashCard_Request(id),
            CancellationToken.None);

        Assert.True(response.IsSuccess);
        Assert.Equal(200, response.StatusCode);
    }

    #endregion

    #region Helpers

    private static ExtendIdentityUser MakeUser(long id = 1)
    {
        return new ExtendIdentityUser
        {
            Id = id,
            Email = "john@doe.com",
            UserName = "john@doe.com"
        };
    }

    private static FlashCard MakeCard(ExtendIdentityUser? owner = null, string title = "Test Card",
        string statement = "Initial markdown")
    {
        var user = owner ?? MakeUser();
        return new FlashCard(user, statement, title);
    }

    private static string GenerateETag(string content)
    {
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(content));
        return $"W/\"{Convert.ToHexString(hashBytes)}\"";
    }

    #endregion

    #region AutoSaveFlashCard Tests (CORRIGIDOS E EXPANDIDOS)

    [Fact]
    public async Task AutoSaveFlashCard_HappyPath_Returns200AndNewETag()
    {
        // Arrange
        var user = MakeUser();
        var card = MakeCard(user, "Initial content");
        var initialETag = GenerateETag(card.Statement);
        var newStatement = "Updated content";

        var repo = new Mock<FocaAi.Application.StudyContext.FlashCard.AutoSaveFlashCard.Contracts.IRepository>();
        // CORREÇÃO: Mock configurado para o método correto (GetByIdAndOwnerAsync).
        repo.Setup(r => r.GetByIdAndOwnerAsync(card.Id, user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(card);
        repo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var handler = new AutoSaveFlashCard_Handler(repo.Object);

        // CORREÇÃO: O construtor do Command foi ajustado para passar todos os parâmetros necessários.
        var request = new AutoSaveFlashCard_Request(
            card.Id,
            newStatement,
            user.Id,
            initialETag);

        // Act
        var response = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.True(response.IsSuccess);
        Assert.Equal(200, response.StatusCode);
        Assert.Equal(newStatement, card.Statement); // Verifica se o objeto foi modificado.
        Assert.NotNull(response.ETag);
        Assert.NotEqual(initialETag, response.ETag); // O ETag deve ser novo.
        repo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AutoSaveFlashCard_CardNotFoundOrWrongOwner_Returns404()
    {
        // Arrange
        var user = MakeUser();
        var cardId = Guid.NewGuid();

        var repo = new Mock<FocaAi.Application.StudyContext.FlashCard.AutoSaveFlashCard.Contracts.IRepository>();
        // CORREÇÃO: O mock agora retorna null para simular card não encontrado ou de outro dono.
        repo.Setup(r => r.GetByIdAndOwnerAsync(cardId, user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((FlashCard?)null);

        var handler = new AutoSaveFlashCard_Handler(repo.Object);
        var request = new AutoSaveFlashCard_Request(cardId, "content", user.Id, "any-etag");

        // Act
        var response = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.False(response.IsSuccess);
        Assert.Equal(404, response.StatusCode);
    }

    [Fact]
    public async Task AutoSaveFlashCard_MismatchedETag_Returns412()
    {
        // Arrange
        var user = MakeUser();
        var card = MakeCard(user, "Server content");
        var serverETag = GenerateETag(card.Statement);
        var clientETag = "W/\"stale-etag-from-client\""; // ETag obsoleto

        var repo = new Mock<FocaAi.Application.StudyContext.FlashCard.AutoSaveFlashCard.Contracts.IRepository>();
        repo.Setup(r => r.GetByIdAndOwnerAsync(card.Id, user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(card);

        var handler = new AutoSaveFlashCard_Handler(repo.Object);
        var request = new AutoSaveFlashCard_Request(card.Id, "New content", user.Id, clientETag);

        // Act
        var response = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.False(response.IsSuccess);
        Assert.Equal(412, response.StatusCode); // 412 Precondition Failed
        Assert.Contains("O estado do FlashCard mudou", response.Message);
    }

    [Fact]
    public async Task AutoSaveFlashCard_NoChangeInStatement_Returns200WithSameETag()
    {
        // Arrange
        var user = MakeUser();
        var card = MakeCard(user, "Same old content");
        var initialETag = GenerateETag(card.Statement);

        var repo = new Mock<FocaAi.Application.StudyContext.FlashCard.AutoSaveFlashCard.Contracts.IRepository>();
        repo.Setup(r => r.GetByIdAndOwnerAsync(card.Id, user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(card);

        var handler = new AutoSaveFlashCard_Handler(repo.Object);
        var request = new AutoSaveFlashCard_Request(card.Id, card.Statement, user.Id, initialETag);

        // Act
        var response = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.True(response.IsSuccess);
        Assert.Equal(200, response.StatusCode);
        Assert.Equal(initialETag, response.ETag); // ETag não deve mudar
        Assert.Contains("Nenhuma alteração detectada", response.Message);
        // O SaveChangesAsync não deve ser chamado
        repo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AutoSaveFlashCard_SaveFailure_Returns500()
    {
        // Arrange
        var user = MakeUser();
        var card = MakeCard(user, "Initial content");
        var initialETag = GenerateETag(card.Statement);

        var repo = new Mock<FocaAi.Application.StudyContext.FlashCard.AutoSaveFlashCard.Contracts.IRepository>();
        repo.Setup(r => r.GetByIdAndOwnerAsync(card.Id, user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(card);
        repo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new Exception("DB error"));

        var handler = new AutoSaveFlashCard_Handler(repo.Object);
        var request = new AutoSaveFlashCard_Request(card.Id, "New content", user.Id, initialETag);

        // Act
        var response = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.False(response.IsSuccess);
        Assert.Equal(500, response.StatusCode);
    }

    #endregion
}