using Microsoft.EntityFrameworkCore;
using TenantManagement.Domain.Entities;

namespace TenantManagement.Infrastructure.Persistence;

public class TenantDbContext : DbContext
{
   

        public TenantDbContext(
            DbContextOptions<TenantDbContext> options)
            : base(options)
        {
        }

        public DbSet<Tenant> Tenants => Set<Tenant>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Tenant>(entity =>
            {
                entity.ToTable("Tenants");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(x => x.DatabaseStrategy)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(x => x.ConnectionStringSecretName)
                    .HasMaxLength(250);

                entity.Property(x => x.ProvisioningStatus)
                    .IsRequired()
                    .HasMaxLength(30);

                entity.Property(x => x.ProductDatabaseName)
                    .HasMaxLength(128);

                entity.Property(x => x.OrderDatabaseName)
                    .HasMaxLength(128);

                entity.Property(x => x.ProvisioningError)
                    .HasMaxLength(2000);

                entity.HasIndex(x => x.Name);
            });
        }
    }