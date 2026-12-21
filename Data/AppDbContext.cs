using EfCoreDemo.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace EfCoreDemo.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                ProductId = 1,
                Name = "Notebook",
                PriceCents = 1200,
                Stock = 30
            },
            new Product
            {
                ProductId = 2,
                Name = "Pen",
                PriceCents = 250,
                Stock = 100
            },
            new Product
            {
                ProductId = 3,
                Name = "Handbook",
                PriceCents = 4500,
                Stock = 10
            });
    }
}

