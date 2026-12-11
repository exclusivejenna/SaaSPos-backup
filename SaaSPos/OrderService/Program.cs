using MassTransit;
using Microsoft.EntityFrameworkCore;


using OrderService.Application.Interfaces;
using OrderService.Application.Services;
using OrderService.Infrastructure.Persistence;
using OrderService.Infrastructure.Repositories;
using OrderService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrdrService>();


// =====================================================
// SQL SERVER
// =====================================================

builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConn")
    ));

// =====================================================
// MASS TRANSIT + RABBITMQ





builder.Services.AddMassTransit(x =>
{
    // Register ProductCreated consumer
    x.AddConsumer<ProductConsumer>();

    x.UsingRabbitMq((context, config) =>
    {
        config.Host(
            "localhost",
            h =>
            {
                h.Username("saaspos");
                h.Password("SaaSPos@12345");
            });

        // ProductCreated consumer queue
        config.ReceiveEndpoint(
            "order-created",
            e =>
            {
                e.ConfigureConsumer<ProductConsumer>(context);
            });
    });   
});
var app = builder.Build();

// Configure the HTTP request pipeline

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();