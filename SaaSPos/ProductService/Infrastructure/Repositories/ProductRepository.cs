using Microsoft.EntityFrameworkCore;
using ProductService.Application.Interfaces;
using ProductService.Infrastructure.Persistence;
using ProductService.Domain.Entities;

namespace ProductService.Infrastructure.Repositories;
public sealed class ProductRepository : IProductRepository
{
    private readonly ProductDbContext _dbContext;
    public ProductRepository(ProductDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Product?> GetBySkuAsync(Guid tenantId,string sku,CancellationToken cancellationToken)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId &&
                x.StockKeepingUnit == sku,
                cancellationToken);
    }
    public async Task<IReadOnlyList<Product>> GetAllAsync(Guid tenantId,CancellationToken cancellationToken)
    {
            return await _dbContext.Products
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }
    public async Task AddAsync(Product product,CancellationToken cancellationToken)
    {
        await _dbContext.Products.AddAsync(product,cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}