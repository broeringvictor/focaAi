// File: FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard.Request.cs

using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard;

public record Request(
    Guid Id,
    string Statement,
    Guid? userId,
    string? ETag) : IRequest<Response>;