using FocaAi.Application.PaymentContext.Vouncher.Create.Contracts;
using FocaAi.Domain.PaymentContext.Entities;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.PaymentContext.UseCases.Voucher.Create;

public sealed class Repository(AppDbContext db) : IRepository
{
    public async Task<Domain.PaymentContext.Entities.Voucher?> GetVoucherByCodeAsync(string code, CancellationToken ct)
        => await db.Set<Domain.PaymentContext.Entities.Voucher>()
                   .AsNoTracking()
                   .FirstOrDefaultAsync(v => v.Code == code, ct);

    public async Task AddAsync(Domain.PaymentContext.Entities.Voucher voucher, CancellationToken ct)
        => await db.Set<Domain.PaymentContext.Entities.Voucher>().AddAsync(voucher, ct);

    public async Task SaveChangesAsync(CancellationToken ct)
        => await db.SaveChangesAsync(ct);
}