using Microsoft.EntityFrameworkCore;
using MassTransit;
using ProductService.Domain.Entities;



namespace ProductService.Infrastructure.Persistence;

public class ProductDbContext : DbContext
{ 
    public ProductDbContext(
        DbContextOptions<ProductDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(x => x.Description)
                .HasMaxLength(1000);

            entity.Property(x => x.Price)
                .HasColumnType("decimal(18,2)");

            entity.Property(x => x.StockKeepingUnit)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(x => new
            {
                x.TenantId,
                x.StockKeepingUnit
            })
            .IsUnique();
        });

        //MassTransit Outbox
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();
        modelBuilder.AddInboxStateEntity();
    }
}