using FocaAi.Application.ProductContext.Products.GetBySlug.Contracts;
using FocaAi.Domain.ProductContext.Entities;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.ProductContext.UseCases.GetBySlug;

public class Repository(AppDbContext context) : IRepository
{
    public async Task<Product?> GetSlugAsync(string slug, CancellationToken ct)
        => await context.Products
            .AsTracking()
            .FirstOrDefaultAsync(p => p.Slug.Value == slug, ct);
}