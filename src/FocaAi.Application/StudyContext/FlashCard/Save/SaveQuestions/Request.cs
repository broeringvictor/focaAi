using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.Save.SaveQuestions;

public record Request(SaveQuestionsDto Data, Guid? UserId) : IRequest<Response>;