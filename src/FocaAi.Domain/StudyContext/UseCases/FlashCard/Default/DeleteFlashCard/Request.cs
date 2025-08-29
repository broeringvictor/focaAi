using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.DeleteFlashCard;

public record Request(Guid Id) : IRequest<Response>;