using FocaAi.Application.PaymentContext.Orders.Create.Contracts;
using FocaAi.Application.PaymentContext.Payments.Geteway;
using FocaAi.Domain.PaymentContext.Enums;

namespace FocaAi.Infrastructure.PaymentContext.UseCases.Payments;

public sealed class PaymentGatewayResolver(IEnumerable<IService> services) : IPaymentGatewayResolver
{
    private readonly IEnumerable<IService> _services = services;

    public IService Resolve(EPaymentGatway gateway)
    {
        var service = _services.FirstOrDefault(s => s.Supports(gateway));
        if (service is null)
            throw new InvalidOperationException($"Nenhum serviço de pagamento configurado para o gateway '{gateway}'.");
        return service;
    }
}