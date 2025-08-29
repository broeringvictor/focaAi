using System.Security.Cryptography;
using System.Text;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard.Contracts;
using Moq;

namespace TestxUnit.StudyContext.Flashcards.Handler;

public class AutoSaveHandler
{
    private readonly FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard.Handler _handler;
    private readonly Mock<IRepository> _repositoryMock;

    public AutoSaveHandler()
    {
        _repositoryMock = new Mock<IRepository>();
        _handler = new FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard.Handler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WhenCardNotFoundOrBelongsToAnotherUser_ShouldReturn404()
    {
        // Arrange
        var request = new Request(Guid.NewGuid(), "some statement", 1L, "any-etag");
        _repositoryMock
            .Setup(r => r.GetByIdAndOwnerAsync(request.Id, request.UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((FlashCard?)null);

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.False(response.IsSuccess);
        Assert.Equal(404, response.StatusCode);
        Assert.Equal("FlashCard não encontrado ou pertence a outro usuário", response.Message);
    }

    [Fact]
    public async Task Handle_WhenETagIsMissing_ShouldReturn412()
    {
        // Arrange
        var user = MakeUser();
        var card = MakeCard(user, "initial content");
        var request = new Request(card.Id, "new content", user.Id, null); // ETag nulo
        _repositoryMock
            .Setup(r => r.GetByIdAndOwnerAsync(card.Id, user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(card);

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.False(response.IsSuccess);
        Assert.Equal(412, response.StatusCode);
        Assert.Equal("A requisição deve incluir o cabeçalho If-Match.", response.Message);
    }

    [Fact]
    public async Task Handle_WhenETagIsMismatched_ShouldReturn412()
    {
        // Arrange
        var user = MakeUser();
        var card = MakeCard(user, "server content");
        var request = new Request(card.Id, "new content", user.Id, "stale-client-etag");
        _repositoryMock
            .Setup(r => r.GetByIdAndOwnerAsync(card.Id, user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(card);

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.False(response.IsSuccess);
        Assert.Equal(412, response.StatusCode);
        Assert.Equal("O estado do FlashCard mudou. Por favor, recarregue os dados.", response.Message);
    }

    [Fact]
    public async Task Handle_WhenStatementIsUnchanged_ShouldReturn200WithoutSaving()
    {
        // Arrange
        var user = MakeUser();
        var card = MakeCard(user, "same content");
        var currentETag = GenerateETag(card.Statement);
        var request = new Request(card.Id, card.Statement, user.Id, currentETag);
        _repositoryMock
            .Setup(r => r.GetByIdAndOwnerAsync(card.Id, user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(card);

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.True(response.IsSuccess);
        Assert.Equal(200, response.StatusCode);
        Assert.Equal(currentETag, response.ETag);
        Assert.Equal("Nenhuma alteração detectada.", response.Message);
        _repositoryMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenUpdateStatementThrowsException_ShouldReturn400()
    {
        // Arrange
        var user = MakeUser();
        var card = MakeCard(user, "initial content");
        var currentETag = GenerateETag(card.Statement);
        // O método `UpdateStatement` da entidade lança exceção para strings vazias/espaços
        var invalidStatement = "   ";
        var request = new Request(card.Id, invalidStatement, user.Id, currentETag);
        _repositoryMock
            .Setup(r => r.GetByIdAndOwnerAsync(card.Id, user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(card);

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.False(response.IsSuccess);
        Assert.Equal(400, response.StatusCode);
    }

    [Fact]
    public async Task Handle_WhenSaveChangesFails_ShouldReturn500()
    {
        // Arrange
        var user = MakeUser();
        var card = MakeCard(user, "initial content");
        var currentETag = GenerateETag(card.Statement);
        var request = new Request(card.Id, "new content", user.Id, currentETag);
        _repositoryMock
            .Setup(r => r.GetByIdAndOwnerAsync(card.Id, user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(card);
        _repositoryMock
            .Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database connection failed"));

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.False(response.IsSuccess);
        Assert.Equal(500, response.StatusCode);
        Assert.Equal("Falha ao persistir alterações", response.Message);
    }

    [Fact]
    public async Task Handle_WhenRequestIsValid_ShouldUpdateCardAndReturn200WithNewETag()
    {
        // Arrange
        var user = MakeUser();
        var card = MakeCard(user, "initial content");
        var currentETag = GenerateETag(card.Statement);
        var newStatement = "updated content";
        var request = new Request(card.Id, newStatement, user.Id, currentETag);
        _repositoryMock
            .Setup(r => r.GetByIdAndOwnerAsync(card.Id, user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(card);

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        var newETag = GenerateETag(newStatement);
        Assert.True(response.IsSuccess);
        Assert.Equal(200, response.StatusCode);
        Assert.Equal(newETag, response.ETag);
        Assert.Equal(newStatement, card.Statement); // Verifica se o estado do objeto mudou
        _repositoryMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    #region Helpers

    private static ExtendIdentityUser MakeUser(long id = 1L)
    {
        return new ExtendIdentityUser { Id = id };
    }

    private static FlashCard MakeCard(ExtendIdentityUser owner, string statement)
    {
        return new FlashCard(owner, statement);
    }

    private static string GenerateETag(string content)
    {
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(content));
        return $"W/\"{Convert.ToHexString(hashBytes)}\"";
    }

    #endregion
}