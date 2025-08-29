using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Save.SaveQuestions;

public record Request(SaveQuestionsDto Data, long UserId) : IRequest<Response>;