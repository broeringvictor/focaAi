using FocaAi.Application.ProductContext.Products.Create.Contracts;
using FocaAi.Domain.ProductContext.Entities;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.ProductContext.UseCases.Create;

public class Repository : IRepository
{
    private readonly AppDbContext context;

    public Repository(AppDbContext context) => this.context = context;

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken ct)
        => await context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task AddAsync(Product product, CancellationToken ct)
    {
        await context.Products.AddAsync(product, ct);
        await context.SaveChangesAsync(ct);
    }

    public async Task<bool> ExistsBySlugAsync(string slug, CancellationToken ct)
        => await context.Products.AnyAsync(p => p.Slug.Value == slug && !p.Tracker.IsDeleted, ct);
}