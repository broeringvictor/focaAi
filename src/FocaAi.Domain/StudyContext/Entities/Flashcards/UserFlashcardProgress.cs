using System.ComponentModel.DataAnnotations.Schema;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.ValueObjects;
using FocaAi.Domain.StudyContext.Enums;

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

    public Sm2Progress Progress { get; private set; }

    // Delegated convenience properties used by domain tests and callers.
    // Marked as NotMapped so EF won't attempt to map them as separate columns/backing fields.



    public void UpdateProgress(ReviewResult result)
    {
        Progress = Progress.Update(result);
    }
}