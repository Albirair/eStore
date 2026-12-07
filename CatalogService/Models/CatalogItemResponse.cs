namespace eStore.CatalogService.Models;

/// <summary>Catalog item details, including its current stock and reorder thresholds.</summary>
public sealed record CatalogItemResponse(
    int Id,
    string Name,
    string Description,
    decimal Price,
    string PictureFileName,
    string Type,
    string Brand,
    int AvailableStock,
    int RestockThreshold,
    int MaxStockThreshold,
    bool OnReorder);
