using FocaAi.Domain.PaymentContext.Enums;
using MediatR;

namespace FocaAi.Application.PaymentContext.Orders.Create;

public sealed record Command(
    Guid UserId,
    Guid[] ProductsId,
    EPaymentGatway Gateway,
    string? ReferenceCode
) : IRequest<Response>;
