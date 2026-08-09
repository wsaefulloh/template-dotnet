using DotnetMysqlApi.Models;
using Microsoft.EntityFrameworkCore;

namespace DotnetMysqlApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure table schema and seed data
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasIndex(e => e.Name);

            entity.HasData(
                new Product
                {
                    Id = 1,
                    Name = "Sample Keyboard",
                    Description = "Mechanical RGB Keyboard",
                    Price = 79.99m,
                    StockQuantity = 50,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Product
                {
                    Id = 2,
                    Name = "Ergonomic Mouse",
                    Description = "Wireless Mouse with Silent Click",
                    Price = 49.50m,
                    StockQuantity = 120,
                    CreatedAt = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        });
    }
}
