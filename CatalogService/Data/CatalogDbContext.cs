using eStore.CatalogService.Models;
using Microsoft.EntityFrameworkCore;

namespace eStore.CatalogService.Data;

internal sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options)
    : DbContext(options)
{
    public DbSet<Item> Items => Set<Item>();
    public DbSet<CatalogType> Types => Set<CatalogType>();
    public DbSet<CatalogBrand> Brands => Set<CatalogBrand>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Item>(entity =>
        {
            entity.ToTable("Items");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Id).ValueGeneratedNever();
            entity.Property(item => item.Name).HasMaxLength(200).IsRequired();
            entity.Property(item => item.Description).HasMaxLength(2000).IsRequired();
            entity.Property(item => item.Price).HasPrecision(18, 2);
            entity.Property(item => item.PictureFileName).HasMaxLength(255).IsRequired();
            entity.HasOne(item => item.Type)
                .WithMany(type => type.Items)
                .HasForeignKey(item => item.TypeId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(item => item.Brand)
                .WithMany(brand => brand.Items)
                .HasForeignKey(item => item.BrandId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CatalogType>(entity =>
        {
            entity.ToTable("Types");
            entity.HasKey(type => type.Id);
            entity.Property(type => type.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(type => type.Name).IsUnique();
        });

        modelBuilder.Entity<CatalogBrand>(entity =>
        {
            entity.ToTable("Brands");
            entity.HasKey(brand => brand.Id);
            entity.Property(brand => brand.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(brand => brand.Name).IsUnique();
        });
    }
}
