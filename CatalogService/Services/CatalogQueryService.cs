using eStore.CatalogService.Data;
using eStore.CatalogService.Models;
using Microsoft.EntityFrameworkCore;

namespace eStore.CatalogService.Services;

internal sealed class CatalogQueryService(CatalogDbContext dbContext) : ICatalogService
{
    public Task<CatalogItemResponse[]> GetItemsAsync(CancellationToken cancellationToken) =>
        dbContext.Items
            .AsNoTracking()
            .OrderBy(item => item.Id)
            .Select(item => new CatalogItemResponse(
                item.Id,
                item.Name,
                item.Description,
                item.Price,
                item.PictureFileName,
                item.Type.Name,
                item.Brand.Name,
                item.AvailableStock,
                item.RestockThreshold,
                item.MaxStockThreshold,
                item.OnReorder))
            .ToArrayAsync(cancellationToken);
}
