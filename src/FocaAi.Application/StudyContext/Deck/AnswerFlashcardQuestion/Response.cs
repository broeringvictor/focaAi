namespace FocaAi.Application.StudyContext.Deck.AnswerFlashcardQuestion;

public sealed class Response : SharedContext.Responses.Response
{
    public bool? IsCorrect { get; private set; }
    public string? CorrectAnswerLetter { get; private set; }
    public int? CorrectAnswerIndex { get; private set; }
    public DateTime? NextReviewDate { get; private set; }
    public string? CardStatus { get; private set; }

    public Response(string message, bool isCorrect, string correctAnswerLetter, int correctAnswerIndex, DateTime nextReviewDate, string cardStatus)
    {
        Message = message;
        StatusCode = 200;
        IsCorrect = isCorrect;
        CorrectAnswerLetter = correctAnswerLetter;
        CorrectAnswerIndex = correctAnswerIndex;
        NextReviewDate = nextReviewDate;
        CardStatus = cardStatus;
    }

    public Response(string message, int statusCode)
    {
        Message = message;
        StatusCode = statusCode;
    }
}
