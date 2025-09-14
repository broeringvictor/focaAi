namespace FocaAi.Application.PaymentContext.Vouncher.Create;

public sealed record ResponseData(
    Guid Id,
    string Code,
    decimal Amount,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    bool IsActive,
    bool IsUsed
);
