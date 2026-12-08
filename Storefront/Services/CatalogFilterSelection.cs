namespace eStore.Storefront.Services;

/// <summary>Selected brand and type filters for the catalog page.</summary>
/// <param name="Brand">The selected brand, or an empty string for all brands.</param>
/// <param name="Type">The selected item type, or an empty string for all types.</param>
public sealed record CatalogFilterSelection(string Brand, string Type);
