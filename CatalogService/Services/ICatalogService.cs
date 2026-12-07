using eStore.CatalogService.Models;

namespace eStore.CatalogService.Services;

internal interface ICatalogService
{
    Task<CatalogItemResponse[]> GetItemsAsync(CancellationToken cancellationToken);
}
