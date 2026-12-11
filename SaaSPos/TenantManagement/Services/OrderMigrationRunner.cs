
using Microsoft.EntityFrameworkCore;
using OrderService.Infrastructure.Persistence;

namespace TenantManagement.Services
{
    public class OrderMigrationRunner
    {
        public async Task MigrateAsync(string connectionString)
        {
            var options = new DbContextOptionsBuilder<OrderDbContext>()
                .UseSqlServer(
                    connectionString,
                    sql => sql.MigrationsAssembly(
                        typeof(OrderDbContext).Assembly.FullName))
                .Options;

            await using var context =
                new OrderDbContext(options);

            await context.Database.MigrateAsync();
        }
    }
}
