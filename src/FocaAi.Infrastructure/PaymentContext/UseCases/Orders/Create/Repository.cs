using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FocaAi.Application.PaymentContext.Orders.Create.Contracts;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.PaymentContext.Entities;
using FocaAi.Domain.ProductContext.Entities;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.PaymentContext.UseCases.Orders.Create;

public sealed class Repository(AppDbContext context) : IRepository
{
    public Task<ExtendIdentityUser?> GetUserAsync(Guid id, CancellationToken ct)
    {
        return context.Set<ExtendIdentityUser>()
            .FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public async Task<List<Product>> GetProductsByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct)
    {
        var idList = ids?.ToList() ?? new List<Guid>();
        if (idList.Count == 0) return new List<Product>();

        // Tracked query to avoid EF trying to insert Products when attaching to Order
        return await context.Set<Product>()
            .Where(p => idList.Contains(p.Id))
            .ToListAsync(ct);
    }

    public Task<UserInformation?> GetUserInformationAsync(Guid id, CancellationToken ct)
    {
        // Owned VOs materialize with the aggregate; explicit Include not required for owned refs.
        return context.Set<UserInformation>()
            .FirstOrDefaultAsync(x => x.UserId == id, ct);
    }

    public Task<Domain.PaymentContext.Entities.Voucher?> GetVoucherByCodeAsync(string code, CancellationToken ct)
    {
        // Tracked because it may be modified/used later in the flow
        return context.Set<Domain.PaymentContext.Entities.Voucher>()
            .FirstOrDefaultAsync(v => v.VoucherCode.Value == code, ct);
    }

    public async Task AddAsync(Order order, CancellationToken ct)
    {
        await context.Set<Order>().AddAsync(order, ct);
    }

    public Task SaveChangesAsync(CancellationToken ct)
    {
        return context.SaveChangesAsync(ct);
    }

    public async Task<bool> TryApplyVoucherAsync(Order order, string voucherCode, DateTime utcNow, CancellationToken ct)
    {
        // Busca o voucher (rastreados para permitir atualização de uso)
        var voucher = await context.Set<Domain.PaymentContext.Entities.Voucher>()
            .FirstOrDefaultAsync(v => v.VoucherCode.Value == voucherCode, ct);

        if (voucher is null)
            return false;

        // Verifica se está ativo e não usado no instante informado
        if (!voucher.DiscountValidity.Evaluate(utcNow))
            return false;

        // Aplica o valor na Order e marca o voucher como usado
        order.ApplyVoucher(voucher);
        voucher.Use(utcNow);

        return true;
    }
}