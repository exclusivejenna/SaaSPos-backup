using MassTransit;
using ProductService.Application.Interfaces;
using ProductService.Domain.Entities;
using Contracts;
using ProductService.Application.DTOs;


namespace ProductService.Application.Services;
public sealed class ProductsService : IProductsService
{
    private readonly IProductRepository _repository;
    private readonly IPublishEndpoint _publishEndpoint;

    public ProductsService(
        IProductRepository repository,
        IPublishEndpoint publishEndpoint)
    {
        _repository = repository;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<ProductDto> CreateAsync(
        Guid tenantId,
        CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var existingProduct = await _repository.GetBySkuAsync(
            tenantId,
            request.StockKeepingUnit,
            cancellationToken);

        if (existingProduct is not null)
        {
            throw new InvalidOperationException(
                "A product with this SKU already exists for this tenant.");
        }

        var product = new Product(
            tenantId,
            request.Name,
            request.Description,
            request.Price,
            request.StockKeepingUnit);

        await _repository.AddAsync(product,cancellationToken);
       // await _repository.SaveChangesAsync(cancellationToken);

        var productCreatedEvent = new ProductCreated
        {
            Id = product.Id,
            TenantId = product.TenantId,
            Name = product.Name,
            StockKeepingUnit = product.StockKeepingUnit,
            Price = product.Price,
            CreatedAtUtc = product.CreatedAtUtc
        };

        await _publishEndpoint.Publish(
            productCreatedEvent,
            cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
        return Map(product);
    }

    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var products = await _repository.GetAllAsync(
            tenantId,
            cancellationToken);

        return products
            .Select(Map)
            .ToList();
    }

    private static ProductDto Map(Product product)
    {
        return new ProductDto(
            product.Id,
            product.TenantId,
            product.Name,
            product.Description,
            product.Price,
            product.StockKeepingUnit,
            product.IsActive,
            product.CreatedAtUtc);
    }
}