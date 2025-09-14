using MediatR;

namespace FocaAi.Application.PaymentContext.Vouncher.Create;

public sealed record Command(
    string Code,
    decimal Amount,
    string Title,
    string? Description,
    string? Note,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string CreatedByEmail
) : IRequest<Response>;
