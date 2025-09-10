using FocaAi.Domain.ProductContext.Entities;

namespace FocaAi.Application.ProductContext.Products.ListAll.Contracts;

public interface IRepository : FocaAi.Domain.SharedContext.Repository.Abstractions.IRepository<Product>
{
    Task<List<Product>> ListAsync(CancellationToken ct);
}
