using FocaAi.Application.PaymentContext.Orders.Create.Contracts;
using FocaAi.Domain.PaymentContext.Entities;
using MediatR;
using System.Transactions;

namespace FocaAi.Application.PaymentContext.Orders.Create;

public sealed class Handler(IRepository repository) : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command request, CancellationToken ct)
    {
        if (request.UserId == Guid.Empty)
            throw new ArgumentException("UserId inválido", nameof(request.UserId));

        if (request.ProductsId is null || request.ProductsId.Length == 0)
            throw new ArgumentException("É necessário informar ao menos um produto", nameof(request.ProductsId));

        // 1) Load user
        var user = await repository.GetUserAsync(request.UserId, ct)
                   ?? throw new InvalidOperationException("Usuário não encontrado");

        // 1.1) Validar se o UserInformation está preenchido para ordem de pagamento
        var userInformation = await repository.GetUserInformationAsync(request.UserId, ct);
        if (userInformation is null || !userInformation.IsReadyForPaymentOrder())
            return new Response("Informações do usuário incompletas para prosseguir com a ordem de pagamento.", 400);

        // 2) Load products
        var products = await repository.GetProductsByIdsAsync(request.ProductsId, ct);
        if (products.Count == 0)
            throw new InvalidOperationException("Produtos não encontrados");

        // 3) Voucher (opcional): se informado, validar e aplicar
        var utcNow = DateTime.UtcNow;
        var voucherCode = TryGetVoucherCodeFromRequest(request);
        Voucher? voucher = null;

        if (!string.IsNullOrWhiteSpace(voucherCode))
        {
            var found = await repository.GetVoucherByCodeAsync(voucherCode!, ct)
                        ?? throw new InvalidOperationException("Voucher não encontrado.");

            if (!found.DiscountValidity.Evaluate(utcNow))
                throw new InvalidOperationException("Voucher inválido ou expirado.");

            if (found.IsUsed)
                throw new InvalidOperationException("Voucher já utilizado.");

            voucher = found;
        }

        // 4) Create order (usa voucher quando válido)
        var order = voucher is null
            ? Order.Create(user, products, request.Gateway)
            : Order.Create(user, products, request.Gateway, voucher);

        // 4.1) Persistência atômica: só marcará como usado se tudo salvar com sucesso
        using var tx = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
        if (voucher is not null)
            voucher.Use(utcNow); // idempotente; será persistido apenas se o SaveChanges concluir

        await repository.AddAsync(order, ct);
        await repository.SaveChangesAsync(ct);
        tx.Complete();

        return new Response(
            order.Id,
            order.ReferenceCode.Value,
            order.Subtotal.Value,
            order.Discount.Value,
            order.Total.Value,
            order.Status.Value.ToString()
        );
    }

    // Tenta obter o código do voucher do Command sem alterar sua assinatura
    private static string? TryGetVoucherCodeFromRequest(Command request)
    {
        var t = typeof(Command);
        var prop = t.GetProperty("VoucherCode") ?? t.GetProperty("Voucher");
        var value = prop?.GetValue(request) as string;
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
