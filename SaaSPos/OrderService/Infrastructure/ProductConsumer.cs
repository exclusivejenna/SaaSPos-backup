using Contracts;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Entities;
using OrderService.Infrastructure.Persistence;



///ProductCreated model of product


namespace OrderService.Infrastructure
{
    public class ProductConsumer : IConsumer<ProductCreated>
    {
        private readonly OrderDbContext _dbContext;

        public ProductConsumer(OrderDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Consume(
            ConsumeContext<ProductCreated> context)
        {
            // PUT BREAKPOINT HERE
            var message = context.Message;

            //Console.WriteLine("=================================");
            Console.WriteLine("PRODUCT CREATED RECEIVED");
            //Console.WriteLine($"Product ID: {message.Id}");
            //Console.WriteLine($"Name: {message.Name}");
            //Console.WriteLine($"SKU: {message.StockKeepingUnit}");
            //Console.WriteLine($"Price: {message.Price}");
            //Console.WriteLine("=================================");

            var existingProduct = await _dbContext.Products
                .FirstOrDefaultAsync(
                    x => x.Id == message.Id,
                    context.CancellationToken);

            if (existingProduct != null)
            {
                return;
            }

            var product = new Product
            {
                Id = message.Id,
                TenantId = message.TenantId,
                Name = message.Name,
                StockKeepingUnit = message.StockKeepingUnit,
                Price = message.Price,
                CreatedAtUtc = message.CreatedAtUtc
            };

            _dbContext.Products.Add(product);

            await _dbContext.SaveChangesAsync(
                context.CancellationToken);

            Console.WriteLine("PRODUCT SAVED TO ORDER DATABASE");
        }
    }
}