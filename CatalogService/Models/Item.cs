namespace eStore.CatalogService.Models;

internal sealed class Item
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
    public required string PictureFileName { get; set; }
    public int TypeId { get; set; }
    public CatalogType Type { get; set; } = null!;
    public int BrandId { get; set; }
    public CatalogBrand Brand { get; set; } = null!;
    public int AvailableStock { get; set; }
    public int RestockThreshold { get; set; }
    public int MaxStockThreshold { get; set; }
    public bool OnReorder { get; set; }
}
