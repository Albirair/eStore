using eStore.OrderService.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace eStore.OrderService.Data;

internal sealed class OrderDbContext(DbContextOptions<OrderDbContext> options)
    : DbContext(options)
{
    public DbSet<OrderRecord> Orders => Set<OrderRecord>();
    public DbSet<OrderItemRecord> Items => Set<OrderItemRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderRecord>(entity =>
        {
            entity.ToTable("Orders");
            entity.HasKey(order => order.Id);
            entity.Property(order => order.BuyerId).HasMaxLength(450).IsRequired();
            entity.Property(order => order.Status).HasConversion<string>().HasMaxLength(32);
            entity.HasIndex(order => order.BuyerId);
            entity.OwnsOne(order => order.Address, address =>
            {
                address.Property(value => value.Address)
                    .HasColumnName("ShippingAddress")
                    .HasMaxLength(300)
                    .IsRequired();
                address.Property(value => value.City)
                    .HasColumnName("ShippingCity")
                    .HasMaxLength(100)
                    .IsRequired();
                address.Property(value => value.State)
                    .HasColumnName("ShippingState")
                    .HasMaxLength(100)
                    .IsRequired();
                address.Property(value => value.ZipCode)
                    .HasColumnName("ShippingZipCode")
                    .HasMaxLength(20)
                    .IsRequired();
                address.Property(value => value.Country)
                    .HasColumnName("ShippingCountry")
                    .HasMaxLength(100)
                    .IsRequired();
            });
            entity.Navigation(order => order.Address).IsRequired();
            entity.HasMany(order => order.Items)
                .WithOne(item => item.Order)
                .HasForeignKey(item => item.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItemRecord>(entity =>
        {
            entity.ToTable("OrderItems");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(200).IsRequired();
            entity.Property(item => item.UnitPrice).HasPrecision(18, 2);
            entity.HasIndex(item => new { item.OrderId, item.CatalogItemId }).IsUnique();
        });
    }
}
