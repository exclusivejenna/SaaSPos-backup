
using ProductService.Domain.Entities;

namespace ProductService.Application.Interfaces;

public interface IProductRepository
{
    Task<Product?> GetBySkuAsync(
        Guid tenantId,
        string sku,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Product>> GetAllAsync(
        Guid tenantId,
        CancellationToken cancellationToken);

    Task AddAsync(
        Product product,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(
        CancellationToken cancellationToken);
}