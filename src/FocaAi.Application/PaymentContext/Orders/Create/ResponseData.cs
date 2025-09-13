namespace FocaAi.Application.PaymentContext.Orders.Create;

public sealed record ResponseData(
    Guid Id,
    decimal Price,
    string Status,
    string PaymentLink
);
