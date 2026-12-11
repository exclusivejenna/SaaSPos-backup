using Microsoft.EntityFrameworkCore;
using ProductService.Infrastructure.Persistence;


namespace TenantManagement.Infrastructure.Persistence
{
    public class ProductMigrationRunner
    {
        public async Task MigrateAsync(string connectionString)
        {
            var options = new DbContextOptionsBuilder<ProductDbContext>()
                .UseSqlServer(
                    connectionString,
                    sql => sql.MigrationsAssembly(
                        typeof(ProductDbContext).Assembly.FullName))
                .Options;

            await using var context =
                new ProductDbContext(options);

            await context.Database.MigrateAsync();
        }
    }
}
