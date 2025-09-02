using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.Default.DeleteFlashCard;

public record Command(Guid Id) : IRequest<Response>;