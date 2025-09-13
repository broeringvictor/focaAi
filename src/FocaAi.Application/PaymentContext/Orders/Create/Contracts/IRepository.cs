using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.PaymentContext.ObjectValues;
using FocaAi.Domain.ProductContext.Entities;
using FocaAi.Domain.PaymentContext.Entities;

namespace FocaAi.Application.PaymentContext.Orders.Create.Contracts;

public interface IRepository
{
    Task<ExtendIdentityUser?> GetUserAsync(Guid id, CancellationToken ct);
    Task<List<Product>> GetProductsByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct);
    
    Task<Voucher?> GetVoucherByCodeAsync(string code, CancellationToken ct);
    Task AddAsync(Order order, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}

