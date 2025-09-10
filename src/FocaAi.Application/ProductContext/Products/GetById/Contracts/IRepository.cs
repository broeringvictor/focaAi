using FocaAi.Domain.ProductContext.Entities;

namespace FocaAi.Application.ProductContext.Products.GetById.Contracts;

public interface IRepository : FocaAi.Domain.SharedContext.Repository.Abstractions.IRepository<Product>
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct);
}
