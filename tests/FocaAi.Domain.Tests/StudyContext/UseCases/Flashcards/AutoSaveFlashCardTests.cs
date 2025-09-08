using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FocaAi.Application.StudyContext.FlashCard.AutoSaveFlashCard;
using FocaAi.Application.StudyContext.FlashCard.AutoSaveFlashCard.Contracts;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.SharedContext.Abstractions;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using FocaAi.Domain.StudyContext.Enums;
using Xunit;

namespace FocaAi.Domain.Tests.StudyContext.UseCases.Flashcards;

public class AutoSaveFlashCardTests
{
    private sealed class TestDateTimeProvider : IDateTimeProvider
    {
        private DateTime _now;
        public TestDateTimeProvider(DateTime seed) => _now = seed;
        public DateTime UtcNow => _now;
        public void AdvanceSeconds(int seconds) => _now = _now.AddSeconds(seconds);
    }

    private sealed class FakeRepository : IRepository
    {
        private Flashcard? _card;
        public void Seed(Flashcard card) => _card = card;
        public Task<Flashcard?> GetByIdAndOwnerAsync(Guid id, Guid? ownerId, CancellationToken cancellationToken)
            => Task.FromResult(_card != null && _card.Id == id && _card.UserId == ownerId ? _card : null);
        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private static ExtendIdentityUser NewUser() => new()
    {
        Id = Guid.NewGuid(),
        UserName = "tester",
        Email = "tester@example.com"
    };

    private static string ComputeEtag(string content)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(content));
        return $"W/\"{Convert.ToHexString(hash)}\""; // uppercase hex to match handler
    }

    [Fact(DisplayName = "AutoSave: Missing If-Match returns 412")]
    public async Task AutoSave_MissingIfMatch_Returns412()
    {
        // Arrange
        var user = NewUser();
        var card = new Flashcard(user, "Conteudo inicial", "Titulo", LawSubject.DIREITO_CIVIL);
        var repo = new FakeRepository();
        repo.Seed(card);
        var provider = new TestDateTimeProvider(DateTime.UtcNow);
        var handler = new Handler(repo, provider);

        // Act
        var resp = await handler.Handle(new Command(card.Id, "Conteudo inicial", user.Id, null), CancellationToken.None);

        // Assert
        Assert.Equal(412, resp.StatusCode);
        Assert.Contains("If-Match", resp.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact(DisplayName = "AutoSave: Unchanged statement returns same ETag and 'Nenhuma alteração'")]
    public async Task AutoSave_Unchanged_ReturnsSameEtag()
    {
        // Arrange
        var user = NewUser();
        var initialStatement = "Conteudo inicial";
        var card = new Flashcard(user, initialStatement, "Titulo", LawSubject.DIREITO_CIVIL);
        var initialEtag = ComputeEtag(initialStatement);
        var repo = new FakeRepository();
        repo.Seed(card);
        var provider = new TestDateTimeProvider(DateTime.UtcNow);
        var handler = new Handler(repo, provider);

        // Act
        var resp = await handler.Handle(new Command(card.Id, initialStatement, user.Id, initialEtag), CancellationToken.None);

        // Assert
        Assert.Equal(200, resp.StatusCode);
        Assert.Equal("Nenhuma alteração detectada.", resp.Message);
        Assert.Equal(initialEtag, resp.ETag);
    }

    [Fact(DisplayName = "AutoSave: Changed statement produces new ETag")]
    public async Task AutoSave_Changed_ProducesNewEtag()
    {
        // Arrange
        var user = NewUser();
        var initialStatement = "Conteudo inicial";
        var card = new Flashcard(user, initialStatement, "Titulo", LawSubject.DIREITO_CIVIL);
        var initialEtag = ComputeEtag(initialStatement);
        var repo = new FakeRepository();
        repo.Seed(card);
        var provider = new TestDateTimeProvider(DateTime.UtcNow);
        var handler = new Handler(repo, provider);

        // Act - change content
        var newStatement = "Conteudo alterado";
        var resp = await handler.Handle(new Command(card.Id, newStatement, user.Id, initialEtag), CancellationToken.None);

        // Assert
        Assert.Equal(200, resp.StatusCode);
        Assert.NotNull(resp.ETag);
        Assert.NotEqual(initialEtag, resp.ETag);
        var expectedNew = ComputeEtag(newStatement);
        Assert.Equal(expectedNew, resp.ETag);
    }
}

