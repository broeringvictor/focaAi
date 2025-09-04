using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.SharedContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.ValueObjects;

namespace FocaAi.Domain.StudyContext.Entities;

public class UserFlashCardProgress 
{
    protected UserFlashCardProgress()
    {
        // EF parameterless constructor: initialize non-nullable navs with null! to satisfy analyzer.
        User = null!;
        Flashcard = null!;
    }

    public UserFlashCardProgress(ExtendIdentityUser user, Flashcard flashcard)
    {
        UserId = user.Id;
        FlashCardId = flashcard.Id;
        User = user;
        Flashcard = flashcard;

        EaseFactor = 2.5;
        IntervalDays = 1;
        NextReviewDate = DateTime.UtcNow.Date;
        CardStatus = CardStatus.NEW;
        LapsedCount = 0;
    }

    public Guid UserId { get; private set; }
    public ExtendIdentityUser User { get; private set; }

    public Guid FlashCardId { get; private set; }
    public Flashcard Flashcard { get; private set; }

    public double EaseFactor { get; private set; }
    public int IntervalDays { get; private set; }
    public DateTime NextReviewDate { get; private set; }
    public CardStatus CardStatus { get; private set; }
    public int LapsedCount { get; private set; }

    public void UpdateProgress(ReviewResult result)
    {
        EaseFactor = result.NewEaseFactor;
        IntervalDays = result.NewIntervalDays;
        NextReviewDate = result.NewNextReviewDate;
        CardStatus = result.NewCardStatus;
        LapsedCount = result.NewLapsedCount;
    }
}