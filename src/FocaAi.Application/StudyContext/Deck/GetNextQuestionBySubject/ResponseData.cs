namespace FocaAi.Application.StudyContext.Deck.GetNextQuestionBySubject;

public sealed record ResponseData(    
Guid QuestionId, 
string Statement,
string AlternativeA,
string AlternativeB,
string AlternativeC,
string AlternativeD);