
using ProductService.Application.DTOs;

using ProductService.Application;

namespace ProductService.Application.Interfaces;

public interface IProductsService
{
    Task<ProductDto> CreateAsync(
        Guid tenantId,CreateProductRequest request,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ProductDto>> GetAllAsync(
        Guid tenantId,
        CancellationToken cancellationToken);
}