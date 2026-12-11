using MassTransit;
using Notification.Worker.Consumers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<ProductCreatedConsumer>();
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(
            "rabbitmq://localhost",
            h =>
            {
                h.Username("saaspos");
                h.Password("SaaSPos@12345");
            });

        cfg.ReceiveEndpoint(
            "notification-product-created",
            e =>
            {
                e.ConfigureConsumer<ProductCreatedConsumer>(
                    context);
            });
    });
});

var host = builder.Build();

await host.RunAsync();