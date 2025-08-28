using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.SaveQuestions;

public record Request(SaveQuestionsDto Data, long UserId) : IRequest<Response>;