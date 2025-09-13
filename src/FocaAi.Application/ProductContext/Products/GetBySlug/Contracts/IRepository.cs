using FocaAi.Domain.ProductContext.Entities;

namespace FocaAi.Application.ProductContext.Products.GetBySlug.Contracts;

public interface IRepository : FocaAi.Domain.SharedContext.Repository.Abstractions.IRepository<Product>
{
    Task<Product?> GetSlugAsync(string slug, CancellationToken cancellationToken);
}