using Contracts;
using MassTransit;

namespace Notification.Worker.Consumers;

public sealed class ProductCreatedConsumer
    : IConsumer<ProductCreated>
{
    public async Task Consume(
        ConsumeContext<ProductCreated> context)
    {
        var message = context.Message;

        Console.WriteLine("======================================");
        Console.WriteLine("ProductCreated event received");
        Console.WriteLine("======================================");

        Console.WriteLine($"Product Id : {message.Id}");
        Console.WriteLine($"Tenant Id  : {message.TenantId}");
        Console.WriteLine($"Product    : {message.Name}");
        Console.WriteLine($"SKU        : {message.StockKeepingUnit}");
        Console.WriteLine($"Price      : {message.Price}");
        Console.WriteLine($"Created At : {message.CreatedAtUtc}");

        await Task.CompletedTask;
    }
}