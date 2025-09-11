using FocaAi.Application.ProductContext.Products.Update.Contracts;
using FocaAi.Domain.ProductContext.Entities;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.ProductContext.UseCases.Update;

public class Repository : IRepository
{
    private readonly AppDbContext context;

    public Repository(AppDbContext context) => this.context = context;

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken ct)
        => await context.Products
            .AsTracking()
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task UpdateAsync(Product product, CancellationToken ct)
    {
        if (context.Entry(product).State == EntityState.Detached)
            context.Products.Update(product);

        await context.SaveChangesAsync(ct);
    }
}