using FocaAi.Domain.ProductContext.Entities;

namespace FocaAi.Application.ProductContext.Products.ListAll.Contracts;

public interface IRepository : FocaAi.Domain.SharedContext.Repository.Abstractions.IRepository<Product>
{
    // Retorna itens paginados (já filtrados) + total antes da paginação e os valores de página efetivos
    Task<(List<Product> Items, int TotalItems, int Page, int PageSize)> ListAsync(int page, int pageSize, string? term, CancellationToken ct);
 
}
