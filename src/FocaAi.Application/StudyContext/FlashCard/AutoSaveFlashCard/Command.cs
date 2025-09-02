// File: FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard.Command.cs

using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.AutoSaveFlashCard;

public record Command(
    Guid Id,
    string Statement,
    Guid? userId,
    string? ETag) : IRequest<Response>;