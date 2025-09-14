using FocaAi.Application.PaymentContext.Orders.Create.Contracts;
using FocaAi.Domain.PaymentContext.Entities;
using MediatR;

namespace FocaAi.Application.PaymentContext.Orders.Create;

public sealed class Handler : IRequestHandler<Command, Response>
{
    private readonly IRepository _repository;

    public Handler(IRepository repository)
    {
        _repository = repository;
    }
    
    

    public async Task<Response> Handle(Command request, CancellationToken ct)
    {
        if (request.UserId == Guid.Empty)
            throw new ArgumentException("UserId inválido", nameof(request.UserId));

        if (request.ProductsId is null || request.ProductsId.Length == 0)
            throw new ArgumentException("É necessário informar ao menos um produto", nameof(request.ProductsId));

        // 1) Load user
        var user = await _repository.GetUserAsync(request.UserId, ct)
                   ?? throw new InvalidOperationException("Usuário não encontrado");

        // 1.1) Validar se o UserInformation está preenchido para ordem de pagamento
        var userInformation = await _repository.GetUserInformationAsync(request.UserId, ct);
        if (userInformation is null || !userInformation.IsReadyForPaymentOrder())
            throw new InvalidOperationException("Informações do usuário incompletas para prosseguir com a ordem de pagamento.");

        // 2) Load products
        var products = await _repository.GetProductsByIdsAsync(request.ProductsId, ct);
        if (products.Count == 0)
            throw new InvalidOperationException("Produtos não encontrados");

        // 3) Create order (gateway via enum; referenceCode opcional ainda não aplicado)
        var order = Order.Create(user, products, request.Gateway);
        

        // 4) Persist
        await _repository.AddAsync(order, ct);
        await _repository.SaveChangesAsync(ct);

        return new Response(
            order.Id,
            order.ReferenceCode.Value,
            order.Subtotal.Value,
            order.Discount.Value,
            order.Total.Value,
            order.Status.Value.ToString()
        );
    }
}
