using FocaAi.Domain.PaymentContext.Entities;
using FocaAi.Domain.SharedContext.Repository.Abstractions;

namespace FocaAi.Application.PaymentContext.Vouncher.Create.Contracts;

public interface IRepository : IRepository<Voucher>
{
    Task<Voucher?> GetVoucherByCodeAsync(string code, CancellationToken ct);
    Task AddAsync(Voucher voucher, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
