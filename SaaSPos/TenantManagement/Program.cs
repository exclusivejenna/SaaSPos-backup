using Microsoft.EntityFrameworkCore;
using SaaSPos.Common.MultiTenancy.Database;
using TenantManagement.Infrastructure.Persistence;
using TenantManagement.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
//var keyVaultUri =
//    builder.Configuration["AzureKeyVault:VaultUri"];

//if (!string.IsNullOrWhiteSpace(keyVaultUri))
//{
//    builder.Services.AddSingleton(
//        new SecretClient(
//            new Uri(keyVaultUri),
//            new DefaultAzureCredential()));
//}
builder.Services.AddDbContext<TenantDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConn")
    ));
// Tenant services
builder.Services.AddScoped<ITenantService, TenantService>();
// Database provisioning services
builder.Services.AddScoped<SqlServerDatabaseCreator>();
builder.Services.AddScoped<ProductMigrationRunner>();
builder.Services.AddScoped<OrderMigrationRunner>();
builder.Services.AddScoped<TenantDatabaseProvisioningService>();
// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();