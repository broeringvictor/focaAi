using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.ValueObjects;

namespace FocaAi.Domain.StudyContext.Entities.Flashcards;

public class UserFlashCardProgress 
{
    protected UserFlashCardProgress()
    {
        // EF parameterless constructor: initialize non-nullable navs with null! to satisfy analyzer.
        User = null!;
        Flashcard = null!;
        Progress = Sm2Progress.CreateDefault();
    }

    public UserFlashCardProgress(ExtendIdentityUser user, Flashcard flashcard)
    {
        UserId = user.Id;
        FlashCardId = flashcard.Id;
        User = user;
        Flashcard = flashcard;

        Progress = Sm2Progress.CreateDefault();
    }

    public Guid UserId { get; private set; }
    public ExtendIdentityUser User { get; private set; }

    public Guid FlashCardId { get; private set; }
    public Flashcard Flashcard { get; private set; }

    // Removidos setters diretos das propriedades primitivas -> encapsuladas
    public Sm2Progress Progress { get; private set; }

    // Backward compatibility (delegates)
    public double EaseFactor => Progress.EaseFactor;
    public int IntervalDays => Progress.IntervalDays;
    public DateTime NextReviewDate => Progress.NextReviewDate;
    public CardStatus CardStatus => Progress.CardStatus;
    public int LapsedCount => Progress.LapsedCount;

    public void UpdateProgress(ReviewResult result)
    {
        Progress = Progress.Update(result);
    }
}