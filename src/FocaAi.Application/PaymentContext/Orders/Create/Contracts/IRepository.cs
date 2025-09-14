using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.PaymentContext.ObjectValues;
using FocaAi.Domain.ProductContext.Entities;
using FocaAi.Domain.PaymentContext.Entities;
using FocaAi.Domain.SharedContext.Repository.Abstractions;

namespace FocaAi.Application.PaymentContext.Orders.Create.Contracts;

public interface IRepository : IRepository<Order>
{
    Task<ExtendIdentityUser?> GetUserAsync(Guid id, CancellationToken ct);
    Task<List<Product>> GetProductsByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct);
    
    Task<UserInformation?> GetUserInformationAsync(Guid id, CancellationToken ct);
    Task<Voucher?> GetVoucherByCodeAsync(string code, CancellationToken ct);
    Task AddAsync(Order order, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
    Task<bool> TryApplyVoucherAsync(Order order, string voucherCode, DateTime utcNow, CancellationToken ct);
}
