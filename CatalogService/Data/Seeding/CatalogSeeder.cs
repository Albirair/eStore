using System.Text.Json;
using eStore.CatalogService.Models;
using Microsoft.EntityFrameworkCore;

namespace eStore.CatalogService.Data.Seeding;

internal static class CatalogSeeder
{
    private const int InitialAvailableStock = 100;
    private const int RestockThreshold = 10;
    private const int MaxStockThreshold = 200;

    public static async Task SeedIfEmptyAsync(
        CatalogDbContext dbContext,
        string contentRootPath,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        if (await dbContext.Items.AnyAsync(cancellationToken))
        {
            return;
        }

        string seedFilePath = Path.Combine(contentRootPath, "catalog.json");
        await using FileStream seedFile = File.OpenRead(seedFilePath);
        List<CatalogSeedItem> seedItems = await JsonSerializer.DeserializeAsync<List<CatalogSeedItem>>(
            seedFile,
            cancellationToken: cancellationToken)
            ?? throw new InvalidDataException($"Catalog seed file '{seedFilePath}' contains no item data.");

        if (seedItems.Count == 0)
        {
            throw new InvalidDataException($"Catalog seed file '{seedFilePath}' contains no item data.");
        }

        if (seedItems.Any(item =>
                string.IsNullOrWhiteSpace(item.Type)
                || string.IsNullOrWhiteSpace(item.Brand)
                || string.IsNullOrWhiteSpace(item.Name)
                || string.IsNullOrWhiteSpace(item.Description))
            || seedItems.Select(item => item.Id).Distinct().Count() != seedItems.Count)
        {
            throw new InvalidDataException($"Catalog seed file '{seedFilePath}' contains invalid or duplicate items.");
        }

        dbContext.Types.RemoveRange(await dbContext.Types.ToListAsync(cancellationToken));
        dbContext.Brands.RemoveRange(await dbContext.Brands.ToListAsync(cancellationToken));
        await dbContext.SaveChangesAsync(cancellationToken);

        List<CatalogType> types = seedItems
            .Select(item => item.Type)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .Select(name => new CatalogType { Name = name })
            .ToList();
        List<CatalogBrand> brands = seedItems
            .Select(item => item.Brand)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .Select(name => new CatalogBrand { Name = name })
            .ToList();

        dbContext.Types.AddRange(types);
        dbContext.Brands.AddRange(brands);
        await dbContext.SaveChangesAsync(cancellationToken);

        Dictionary<string, CatalogType> typesByName = types.ToDictionary(type => type.Name, StringComparer.Ordinal);
        Dictionary<string, CatalogBrand> brandsByName = brands.ToDictionary(brand => brand.Name, StringComparer.Ordinal);

        dbContext.Items.AddRange(seedItems.Select(seedItem => new Item
        {
            Id = seedItem.Id,
            Name = seedItem.Name,
            Description = seedItem.Description,
            Price = seedItem.Price,
            PictureFileName = $"{seedItem.Id}.webp",
            Type = typesByName[seedItem.Type],
            Brand = brandsByName[seedItem.Brand],
            AvailableStock = InitialAvailableStock,
            RestockThreshold = RestockThreshold,
            MaxStockThreshold = MaxStockThreshold,
            OnReorder = false
        }));

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
