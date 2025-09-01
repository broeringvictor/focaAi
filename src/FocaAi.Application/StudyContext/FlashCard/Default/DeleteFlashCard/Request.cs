using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.Default.DeleteFlashCard;

public record Request(Guid Id) : IRequest<Response>;