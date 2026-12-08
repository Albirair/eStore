using eStore.CartCheckoutService.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace eStore.CartCheckoutService.Data;

internal sealed class CartDbContext(DbContextOptions<CartDbContext> options)
    : DbContext(options)
{
    public DbSet<CartRecord> Carts => Set<CartRecord>();
    public DbSet<CartItemRecord> Items => Set<CartItemRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CartRecord>(entity =>
        {
            entity.ToTable("Carts");
            entity.HasKey(cart => cart.BuyerId);
            entity.Property(cart => cart.BuyerId).HasMaxLength(450);
            entity.HasMany(cart => cart.Items)
                .WithOne(item => item.Cart)
                .HasForeignKey(item => item.BuyerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CartItemRecord>(entity =>
        {
            entity.ToTable("CartItems");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(200).IsRequired();
            entity.Property(item => item.UnitPrice).HasPrecision(18, 2);
            entity.Property(item => item.PictureUrl).HasMaxLength(500).IsRequired();
            entity.HasIndex(item => new { item.BuyerId, item.CatalogItemId }).IsUnique();
        });
    }
}
