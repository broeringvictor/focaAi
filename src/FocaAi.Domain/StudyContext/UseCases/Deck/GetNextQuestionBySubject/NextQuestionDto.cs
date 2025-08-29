namespace FocaAi.Domain.StudyContext.UseCases.Deck.GetNextQuestionBySubject;

public record NextQuestionDto
{
    public Guid QuestionId { get; init; }
    public string Statement { get; init; }
    public string AlternativeA { get; init; }
    public string AlternativeB { get; init; }
    public string AlternativeC { get; init; }
    public string AlternativeD { get; init; }

    public NextQuestionDto(Entities.Question question)
    {
        QuestionId = question.Id;
        Statement = question.Statement;
        AlternativeA = question.AlternativeA;
        AlternativeB = question.AlternativeB;
        AlternativeC = question.AlternativeC;
        AlternativeD = question.AlternativeD;
    }
}