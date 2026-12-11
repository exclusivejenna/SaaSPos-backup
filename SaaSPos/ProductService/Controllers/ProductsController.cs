using FluentValidation;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using ProductService.Application.Interfaces;
using ProductService.Application.Services;
using ProductService.Application.DTOs;
using SaaSPos.Common.MultiTenancy;
using Contracts;
using ProductService.Application;


namespace ProductService.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly IProductsService _productService;
    private readonly ITenantContext _tenantContext;
    private readonly IValidator<CreateProductRequest> _validator;
    private readonly IPublishEndpoint _publishEndpoint;


    public ProductsController(IProductsService productService,ITenantContext tenantContext,IValidator<CreateProductRequest> validator,        IPublishEndpoint publishEndpoint)
    {
        _productService = productService;
        _tenantContext = tenantContext;
        _validator = validator;
        _publishEndpoint = publishEndpoint;
    }



    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create([FromBody] CreateProductRequest request,CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request,cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult
                .Errors
                .GroupBy(x => x.PropertyName)
                .ToDictionary(
                    x => x.Key,
                    x => x.Select(e => e.ErrorMessage).ToArray());

            return BadRequest(new
            {
                message = "Validation failed.",
                errors
            });
        }

        var tenantId = _tenantContext.TenantId;
        var product = await _productService.CreateAsync(
            tenantId,
            request,
            cancellationToken);
        await _publishEndpoint.Publish(
            new ProductCreated
            {
                Id = product.Id,
                TenantId = product.TenantId,
                Name = product.Name,
                StockKeepingUnit = product.StockKeepingUnit,
                Price = product.Price,
                CreatedAtUtc = product.CreatedAtUtc
            },
            cancellationToken);
            return Created(
            "/api/products",
            product);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAll(CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;
        var products = await _productService.GetAllAsync(tenantId,cancellationToken);
        return Ok(products);
    }
}