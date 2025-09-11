using FocaAi.Application.ProductContext.Products.ListAll.Contracts;
using FocaAi.Domain.ProductContext.Entities;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.ProductContext.UseCases.List;

public class Repository(AppDbContext context) : IRepository
{
    // Paginação + filtro de texto (Title, Description, Slug) aplicados no banco
    public async Task<(List<Product> Items, int TotalItems, int Page, int PageSize)> ListAsync(int page, int pageSize, string? term, CancellationToken ct)
    {
        // Normaliza parâmetros
        if (page < 1) page = 1;
        if (pageSize <= 0) pageSize = 10;
        const int maxPageSize = 100;
        if (pageSize > maxPageSize) pageSize = maxPageSize;

        var query = context.Products
            .AsNoTracking()
            .Where(p => !p.Tracker.IsDeleted); // soft delete

        if (!string.IsNullOrWhiteSpace(term))
        {
            var t = term.Trim().ToLower();
            query = query.Where(p =>
                p.Description.Title.ToLower().Contains(t)
                || (p.Description.Description != null && p.Description.Description.ToLower().Contains(t))
                || p.Slug.Value.ToLower().Contains(t));
        }

        // Ordenação (Title asc)
        query = query.OrderBy(p => p.Description.Title).ThenBy(p => p.Id);

        var totalItems = await query.CountAsync(ct);

        // Ajusta página se exceder
        var totalPages = totalItems == 0 ? 1 : (int)Math.Ceiling(totalItems / (double)pageSize);
        if (page > totalPages) page = totalPages;
        if (page < 1) page = 1; // segurança

        var skip = (page - 1) * pageSize;
        var items = totalItems == 0
            ? new List<Product>()
            : await query.Skip(skip).Take(pageSize).ToListAsync(ct);

        return (items, totalItems, page, pageSize);
    }
}