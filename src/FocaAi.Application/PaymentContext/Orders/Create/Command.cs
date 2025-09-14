using FocaAi.Domain.PaymentContext.Enums;
using MediatR;

namespace FocaAi.Application.PaymentContext.Orders.Create;

public sealed record Command(
    Guid UserId,
    Guid[] ProductsId,
    string? VoucherCode,
    
    EPaymentGatway Gateway,
    string? ReferenceCode
) : IRequest<Response>;
