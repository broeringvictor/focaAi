using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.DeleteFlashCard;

public record Request(Guid Id) : IRequest<Response>;
