using System;
using System.Threading;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.SharedContext.Abstractions;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using FocaAi.Domain.StudyContext.Enums;
using Xunit;

namespace FocaAi.Domain.Tests.StudyContext.Entities;

public class FlashcardTests
{
    private sealed class TestDateTimeProvider(DateTime utcNow) : IDateTimeProvider
    {
        public DateTime UtcNow => utcNow;
    }

    private static ExtendIdentityUser NewUser() => new()
    {
        Id = Guid.NewGuid(),
        UserName = "tester",
        Email = "tester@example.com"
    };

    [Fact]
    public void ShouldCreate_Flashcard_WithoutStatement()
    {
        var user = NewUser();
        var card = new Flashcard(user, null, "Título", LawSubject.DIREITO_PENAL);
        Assert.Null(card.Statement);
        Assert.Equal("Título", card.Title);
        Assert.Equal(LawSubject.DIREITO_PENAL, card.SubjectsId);
    }

    [Fact]
    public void ShouldCreate_Flashcard_WithStatement()
    {
        var user = NewUser();
        var card = new Flashcard(user, " Conteúdo inicial ", "Título", LawSubject.DIREITO_CIVIL);
        Assert.NotNull(card.Statement);
        Assert.Equal("Conteúdo inicial", card.Statement!.Value);
    }

    [Fact]
    public void UpdateStatement_ShouldSetValue_WhenPreviouslyNull()
    {
        var user = NewUser();
        var card = new Flashcard(user, null, "Título", LawSubject.DIREITO_PENAL);
        var provider = new TestDateTimeProvider(DateTime.UtcNow.AddMinutes(1));

        card.UpdateStatement("Novo texto", provider);

        Assert.NotNull(card.Statement);
        Assert.Equal("Novo texto", card.Statement!.Value);
    }

    [Fact]
    public void UpdateStatement_ShouldClear_WhenEmptyPassed()
    {
        var user = NewUser();
        var card = new Flashcard(user, "Um texto", "Título", LawSubject.DIREITO_TRIBUTARIO);
        var provider = new TestDateTimeProvider(DateTime.UtcNow.AddMinutes(1));

        card.UpdateStatement("", provider);

        Assert.Null(card.Statement);
    }

    [Fact]
    public void UpdateStatement_ShouldAdvanceTrackerUpdatedAt()
    {
        var user = NewUser();
        var card = new Flashcard(user, "Texto", "Título", LawSubject.DIREITO_CIVIL);

        var firstUpdated = card.Tracker.UpdatedAtUtc;
        // provider returning a later time
        var provider = new TestDateTimeProvider(firstUpdated.AddSeconds(30));

        card.UpdateStatement("Texto alterado", provider);

        Assert.True(card.Tracker.UpdatedAtUtc > firstUpdated, "UpdatedAtUtc should advance");
        Assert.Equal("Texto alterado", card.Statement!.Value);
    }

    [Fact]
    public void UpdateStatement_Twice_WithClearing_ShouldKeepTrackerAdvancing()
    {
        var user = NewUser();
        var card = new Flashcard(user, "Inicial", "Título", LawSubject.DIREITO_CIVIL);
        var first = card.Tracker.UpdatedAtUtc;
        var provider1 = new TestDateTimeProvider(first.AddSeconds(10));
        card.UpdateStatement("Alterado", provider1);
        var second = card.Tracker.UpdatedAtUtc;
        var provider2 = new TestDateTimeProvider(second.AddSeconds(10));
        card.UpdateStatement("", provider2); // clear
        var third = card.Tracker.UpdatedAtUtc;

        Assert.True(second > first);
        Assert.True(third > second);
        Assert.Null(card.Statement);
    }
}

