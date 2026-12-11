using Microsoft.EntityFrameworkCore;
using ProductService.Application.Interfaces;
using ProductService.Application.Services;
using ProductService.Infrastructure.Persistence;
using ProductService.Infrastructure.Repositories;
using ProductService.Middleware;
using SaaSPos.Common.MultiTenancy;
using FluentValidation;
using ProductService.Application.Validators;
using MassTransit;


var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<ProductDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConn"));
});
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductRequestValidator>();

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductsService, ProductsService>();
builder.Services.AddScoped<ITenantContext, TenantContext>();



builder.Services.AddMassTransit(x =>
{
   x.AddEntityFrameworkOutbox<ProductDbContext>(o =>
   {
       o.UseSqlServer();
       o.UseBusOutbox();
   });

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(
            "rabbitmq://localhost",
            h =>
            {
                h.Username("saaspos");
                h.Password("SaaSPos@12345");
            });
    });
});




var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();
////// MIDDLE WARE ///////
///

//app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseMiddleware<TenantMiddleware>();

app.MapControllers();


app.UseAuthorization();

app.MapControllers();

app.Run();
