using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.Save.SaveQuestions;

public record Command(SaveQuestionsDto Data, Guid? UserId) : IRequest<Response>;