using System.Net.Http.Json;

namespace eStore.CartCheckoutService.Services;

internal sealed class CatalogClient(HttpClient httpClient) : ICatalogClient
{
    public async Task<CatalogItemDetails[]> GetItemsAsync(CancellationToken cancellationToken) =>
        await httpClient.GetFromJsonAsync<CatalogItemDetails[]>("api/catalog", cancellationToken)
        ?? throw new InvalidOperationException("The catalog service returned an empty response.");
}
