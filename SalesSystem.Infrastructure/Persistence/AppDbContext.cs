using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>(e =>
        {
            e.ToTable("CUSTOMERS");
            e.HasKey(x => x.Id);
            e.Property(x => x.FullName).HasColumnName("FULL_NAME").HasMaxLength(200).IsRequired();
            e.Property(x => x.DocumentNumber).HasColumnName("DOCUMENT_NUMBER").HasMaxLength(50).IsRequired();
            e.Property(x => x.Email).HasColumnName("EMAIL").HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<Product>(e =>
        {
            e.ToTable("PRODUCTS");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasColumnName("NAME").HasMaxLength(200).IsRequired();
            e.Property(x => x.Price).HasColumnName("PRICE").HasColumnType("NUMBER(18,2)").IsRequired();
            e.Property(x => x.Stock).HasColumnName("STOCK").IsRequired();
        });

        modelBuilder.Entity<Sale>(e =>
        {
            e.ToTable("SALES");
            e.HasKey(x => x.Id);
            e.Property(x => x.CreatedAt).HasColumnName("CREATED_AT").IsRequired();

            e.HasOne(x => x.Customer)
             .WithMany(c => c.Sales)
             .HasForeignKey(x => x.CustomerId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SaleItem>(e =>
        {
            e.ToTable("SALE_ITEMS");
            e.HasKey(x => x.Id);

            e.Property(x => x.Quantity).HasColumnName("QUANTITY").IsRequired();
            e.Property(x => x.UnitPrice).HasColumnName("UNIT_PRICE").HasColumnType("NUMBER(18,2)").IsRequired();

            e.HasOne(x => x.Sale)
             .WithMany(s => s.Items)
             .HasForeignKey(x => x.SaleId);

            e.HasOne(x => x.Product)
             .WithMany(p => p.SaleItems)
             .HasForeignKey(x => x.ProductId);
        });
    }
}
