namespace eStore.CatalogService.Models;

internal sealed class CatalogBrand
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public ICollection<Item> Items { get; } = new List<Item>();
}
