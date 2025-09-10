using FocaAi.Application.ProductContext.Products.Delete.Contracts;
using FocaAi.Domain.ProductContext.Entities;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.ProductContext.Repositories;

public sealed class DeleteProductRepository : IRepository
{
    private readonly AppDbContext _ctx;
    public DeleteProductRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken ct)
        => await _ctx.Products.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task UpdateAsync(Product product, CancellationToken ct)
    {
        _ctx.Products.Update(product);
        await _ctx.SaveChangesAsync(ct);
    }
}
