using FocaAi.Application.PaymentContext.Orders.Create.Contracts;
using FocaAi.Domain.PaymentContext.Enums;

namespace FocaAi.Application.PaymentContext.Payments.Geteway;

public interface IPaymentGatewayResolver
{
    IService Resolve(EPaymentGatway gateway);
}