using Microsoft.EntityFrameworkCore;
using order.service.Models;

namespace order.service.Data;

public sealed class OrderDbContext(DbContextOptions<OrderDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(order => order.Id);

            entity.Property(order => order.CustomerName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(order => order.ProductName)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(order => order.UnitPrice)
                .HasColumnType("numeric(18,2)");

            entity.Property(order => order.TotalAmount)
                .HasColumnType("numeric(18,2)");

            entity.Property(order => order.Status)
                .IsRequired()
                .HasMaxLength(20);
        });
    }
}
