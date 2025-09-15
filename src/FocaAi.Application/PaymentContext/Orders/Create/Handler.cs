using FocaAi.Application.PaymentContext.Orders.Create.Contracts;
using FocaAi.Domain.PaymentContext.Entities;
using MediatR;
using System.Transactions;

namespace FocaAi.Application.PaymentContext.Orders.Create;

public sealed class Handler(IRepository repository) : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command request, CancellationToken ct)
    {
        #region Validation
        if (!TryValidateRequest(request, out var validationError))
            return validationError!;
        #endregion

        #region LoadUser
        var (userOk, user, userError) = await TryLoadUserAsync(request.UserId, ct);
        if (!userOk) return userError!;
        #endregion

        #region UserInformation check
        var (infoOk, infoError) = await TryEnsureUserInformationAsync(request.UserId, ct);
        if (!infoOk) return infoError!;
        #endregion

        #region LoadProducts
        var (productsOk, products, productsError) = await TryLoadProductsAsync(request.ProductsId, ct);
        if (!productsOk) return productsError!;
        #endregion

        #region Voucher (optional)
        var utcNow = DateTime.UtcNow;
        var voucherCode = TryGetVoucherCodeFromRequest(request);
        var (voucherOk, voucher, voucherError) = await TryLoadAndValidateVoucherAsync(voucherCode, utcNow, ct);
        if (!voucherOk) return voucherError!;
        #endregion

        #region CreateAndPersist (atomic)
        var (ok, order, persistError) = await TryCreateAndPersistAsync(user!, products!, request.Gateway, voucher, utcNow, ct);
        if (!ok) return persistError!;
        #endregion

        #region Success Response
        // ...removido publish de Application (OrderCreatedNotification). 
        // O evento de domínio OrderCreatedDomainEvent é disparado pela entidade Order.

        var data = new ResponseData(
            order!.Id,
            order.Total.Value,
            order.Status.Value.ToString(),
            string.Empty // PaymentLink ainda não implementado (será gerado pelo handler do evento de domínio)
        );
        return new Response("Pedido criado com sucesso.", data);
        #endregion
    }

    #region Private Try helpers

    private static bool TryValidateRequest(Command request, out Response? error)
    {
        if (request.UserId == Guid.Empty)
        {
            error = new Response("UserId inválido.", 400);
            return false;
        }

        if (request.ProductsId is null || request.ProductsId.Length == 0)
        {
            error = new Response("É necessário informar ao menos um produto.", 400);
            return false;
        }

        error = null;
        return true;
    }

    private async Task<(bool ok, Domain.IdentityContext.Entities.ExtendIdentityUser? user, Response? error)>
        TryLoadUserAsync(Guid userId, CancellationToken ct)
    {
        var user = await repository.GetUserAsync(userId, ct);
        if (user is null)
            return (false, null, new Response("Usuário não encontrado.", 404));
        return (true, user, null);
    }

    private async Task<(bool ok, Response? error)> TryEnsureUserInformationAsync(Guid userId, CancellationToken ct)
    {
        var userInformation = await repository.GetUserInformationAsync(userId, ct);
        if (userInformation is null || !userInformation.IsReadyForPaymentOrder())
            return (false, new Response("Informações do usuário incompletas para prosseguir com a ordem de pagamento.", 400));
        return (true, null);
    }

    private async Task<(bool ok, List<Domain.ProductContext.Entities.Product>? products, Response? error)>
        TryLoadProductsAsync(IEnumerable<Guid> productIds, CancellationToken ct)
    {
        var list = await repository.GetProductsByIdsAsync(productIds, ct);
        if (list.Count == 0)
            return (false, null, new Response("Produtos não encontrados.", 404));
        return (true, list, null);
    }

    private async Task<(bool ok, Voucher? voucher, Response? error)>
        TryLoadAndValidateVoucherAsync(string? code, DateTime utcNow, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(code))
            return (true, null, null); // voucher é opcional

        var voucher = await repository.GetVoucherByCodeAsync(code, ct);
        if (voucher is null)
            return (false, null, new Response("Voucher não encontrado.", 404));

        if (!voucher.DiscountValidity.Evaluate(utcNow))
            return (false, null, new Response("Voucher inválido ou expirado.", 400));

        if (voucher.IsUsed)
            return (false, null, new Response("Voucher já utilizado.", 400));

        return (true, voucher, null);
    }

    private async Task<(bool ok, Domain.PaymentContext.Entities.Order? order, Response? error)>
        TryCreateAndPersistAsync(
            Domain.IdentityContext.Entities.ExtendIdentityUser user,
            List<Domain.ProductContext.Entities.Product> products,
            Domain.PaymentContext.Enums.EPaymentGatway gateway,
            Voucher? voucher,
            DateTime utcNow,
            CancellationToken ct)
    {
        try
        {
            var order = voucher is null
                ? Domain.PaymentContext.Entities.Order.Create(user, products, gateway)
                : Domain.PaymentContext.Entities.Order.Create(user, products, gateway, voucher);

            using var tx = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            if (voucher is not null)
                voucher.Use(utcNow); // só persistirá se SaveChanges concluir

            await repository.AddAsync(order, ct);
            await repository.SaveChangesAsync(ct);
            tx.Complete();

            return (true, order, null);
        }
        catch
        {
            return (false, null, new Response("Falha ao criar o pedido. Tente novamente.", 500));
        }
    }

    // Tenta obter o código do voucher do Command sem alterar sua assinatura
    private static string? TryGetVoucherCodeFromRequest(Command request)
    {
        var t = typeof(Command);
        var prop = t.GetProperty("VoucherCode") ?? t.GetProperty("Voucher");
        var value = prop?.GetValue(request) as string;
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    #endregion
}
