using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.DeleteFlashCard;

public record Request(Guid Id) : IRequest<Response>;
