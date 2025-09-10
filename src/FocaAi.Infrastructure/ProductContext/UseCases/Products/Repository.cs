using FocaAi.Application.ProductContext.Products.Contracts;
using FocaAi.Domain.ProductContext.Entities;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
// Usings adicionais para implementar todas as interfaces específicas
using CreateRepo = FocaAi.Application.ProductContext.Products.Create.Contracts;
using UpdateRepo = FocaAi.Application.ProductContext.Products.Update.Contracts;
using GetByIdRepo = FocaAi.Application.ProductContext.Products.GetById.Contracts;
using ListAllRepo = FocaAi.Application.ProductContext.Products.ListAll.Contracts;

namespace FocaAi.Infrastructure.ProductContext.UseCases.Products;

public class Repository(AppDbContext db) :
    IRepository, // interface unificada
    CreateRepo.IRepository,
    UpdateRepo.IRepository,
    GetByIdRepo.IRepository,
    ListAllRepo.IRepository
{
    private readonly AppDbContext _db = db;

    public async Task AddAsync(Product product, CancellationToken ct)
    {
        _db.Products.Add(product);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task<List<Product>> ListAsync(CancellationToken ct)
    {
        return await _db.Products.AsNoTracking().ToListAsync(ct);
    }

    public async Task UpdateAsync(Product product, CancellationToken ct)
    {
        _db.Products.Update(product);
        await _db.SaveChangesAsync(ct);
    }
}
