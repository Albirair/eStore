namespace eStore.CatalogService.Data.Seeding;

internal sealed record CatalogSeedItem
{
    public required int Id { get; init; }
    public required string Type { get; init; }
    public required string Brand { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required decimal Price { get; init; }
}
