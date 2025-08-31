using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.UseCases.Deck.GetNextQuestionBySubject;

public sealed record ResponseData(    
Guid QuestionId, 
string Statement,
string AlternativeA,
string AlternativeB,
string AlternativeC,
string AlternativeD);