// File: FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard.Request.cs

using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard;

public record Request(
    Guid Id,
    string Statement,
    long UserId,
    string? ETag) : IRequest<Response>;