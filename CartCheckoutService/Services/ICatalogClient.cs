namespace eStore.CartCheckoutService.Services;

internal interface ICatalogClient
{
    Task<CatalogItemDetails[]> GetItemsAsync(CancellationToken cancellationToken);
}

internal sealed record CatalogItemDetails(
    int Id,
    string Name,
    decimal Price,
    string PictureFileName);
