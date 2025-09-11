using FocaAi.Domain.ProductContext.Entities;

namespace FocaAi.Application.ProductContext.Products.Create.Contracts;

public interface IRepository : FocaAi.Domain.SharedContext.Repository.Abstractions.IRepository<Product>
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(Product product, CancellationToken ct);
    Task<bool> ExistsBySlugAsync(string slug, CancellationToken ct);
}
