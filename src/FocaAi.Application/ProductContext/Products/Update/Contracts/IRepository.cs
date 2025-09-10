using FocaAi.Domain.ProductContext.Entities;

namespace FocaAi.Application.ProductContext.Products.Update.Contracts;

public interface IRepository : FocaAi.Domain.SharedContext.Repository.Abstractions.IRepository<Product>
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct);
    Task UpdateAsync(Product product, CancellationToken ct);
}
