using FocaAi.Application.ProductContext.Products.GetById.Contracts;
using FocaAi.Domain.ProductContext.Entities;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.ProductContext.UseCases.GetById;

public class Repository : IRepository
{
    private readonly AppDbContext context;

    public Repository(AppDbContext context) => this.context = context;
 
    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken ct)
        => await context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, ct);
}