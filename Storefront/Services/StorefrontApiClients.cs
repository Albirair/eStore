using System.Net.Http.Json;
using System.Security.Claims;

namespace eStore.Storefront.Services;

internal sealed record CatalogItem(
    int Id,
    string Name,
    string Description,
    decimal Price,
    string PictureFileName,
    string Type,
    string Brand)
{
    public string PictureUrl => $"/api/catalog/images/{Uri.EscapeDataString(PictureFileName)}";
}

internal sealed record CartItem(
    int CatalogItemId,
    string Name,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal,
    string PictureUrl);

internal sealed record CartSnapshot(
    string BuyerId,
    IReadOnlyList<CartItem> Items,
    int TotalItems,
    decimal TotalPrice);

internal sealed record OrderItem(
    int CatalogItemId,
    string Name,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);

internal sealed record OrderAddress(
    string Address,
    string City,
    string State,
    string ZipCode,
    string Country);

internal sealed record StorefrontOrder(
    Guid Id,
    string BuyerId,
    string Status,
    DateTimeOffset CreatedAt,
    IReadOnlyList<OrderItem> Items,
    OrderAddress Address)
{
    public decimal Total => Items.Sum(item => item.LineTotal);
}

internal sealed record CheckoutAddress(
    string Address,
    string City,
    string State,
    string ZipCode,
    string Country);

internal sealed record CheckoutResult(Guid OrderId);

internal interface ICatalogStoreClient
{
    Task<CatalogItem[]> GetItemsAsync(CancellationToken cancellationToken);
}

internal sealed class CatalogStoreClient(HttpClient httpClient) : ICatalogStoreClient
{
    public async Task<CatalogItem[]> GetItemsAsync(CancellationToken cancellationToken) =>
        await httpClient.GetFromJsonAsync<CatalogItem[]>("api/catalog", cancellationToken)
        ?? throw new InvalidOperationException("The catalog service returned an empty response.");
}

internal interface ICartStoreClient
{
    Task<CartSnapshot> GetAsync(string buyerId, CancellationToken cancellationToken);
    Task<CartSnapshot> AddItemAsync(string buyerId, int catalogItemId, int quantity, CancellationToken cancellationToken);
    Task<CartSnapshot> UpdateItemAsync(string buyerId, int catalogItemId, int quantity, CancellationToken cancellationToken);
    Task RemoveItemAsync(string buyerId, int catalogItemId, CancellationToken cancellationToken);
    Task<CheckoutResult> CheckoutAsync(string buyerId, CheckoutAddress address, CancellationToken cancellationToken);
}

internal sealed class CartStoreClient(HttpClient httpClient) : ICartStoreClient
{
    public Task<CartSnapshot> GetAsync(string buyerId, CancellationToken cancellationToken) =>
        SendForJsonAsync<CartSnapshot>(
            CreateRequest(HttpMethod.Get, "api/cart", buyerId),
            cancellationToken);

    public Task<CartSnapshot> AddItemAsync(
        string buyerId,
        int catalogItemId,
        int quantity,
        CancellationToken cancellationToken) =>
        SendForJsonAsync<CartSnapshot>(
            CreateJsonRequest(
                HttpMethod.Post,
                "api/cart/items",
                buyerId,
                new AddCartItemRequest(catalogItemId, quantity)),
            cancellationToken);

    public Task<CartSnapshot> UpdateItemAsync(
        string buyerId,
        int catalogItemId,
        int quantity,
        CancellationToken cancellationToken) =>
        SendForJsonAsync<CartSnapshot>(
            CreateJsonRequest(
                HttpMethod.Put,
                $"api/cart/items/{catalogItemId}",
                buyerId,
                new UpdateCartItemRequest(quantity)),
            cancellationToken);

    public async Task RemoveItemAsync(
        string buyerId,
        int catalogItemId,
        CancellationToken cancellationToken)
    {
        using HttpRequestMessage request = CreateRequest(
            HttpMethod.Delete,
            $"api/cart/items/{catalogItemId}",
            buyerId);
        using HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public Task<CheckoutResult> CheckoutAsync(
        string buyerId,
        CheckoutAddress address,
        CancellationToken cancellationToken) =>
        SendForJsonAsync<CheckoutResult>(
            CreateJsonRequest(
                HttpMethod.Post,
                "api/checkout",
                buyerId,
                new CheckoutRequest(address)),
            cancellationToken);

    private static HttpRequestMessage CreateJsonRequest<T>(
        HttpMethod method,
        string path,
        string buyerId,
        T content)
    {
        HttpRequestMessage request = CreateRequest(method, path, buyerId);
        request.Content = JsonContent.Create(content);
        return request;
    }

    private static HttpRequestMessage CreateRequest(HttpMethod method, string path, string buyerId)
    {
        HttpRequestMessage request = new(method, path);
        request.Headers.TryAddWithoutValidation("X-Authenticated-User", buyerId);
        return request;
    }

    private async Task<T> SendForJsonAsync<T>(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        using (request)
        using (HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken))
        {
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>(cancellationToken)
                ?? throw new InvalidOperationException("The service returned an empty response.");
        }
    }

    private sealed record AddCartItemRequest(int CatalogItemId, int Quantity);
    private sealed record UpdateCartItemRequest(int Quantity);
    private sealed record CheckoutRequest(CheckoutAddress Address);
}

internal interface IOrderStoreClient
{
    Task<StorefrontOrder[]> GetOrdersAsync(string buyerId, CancellationToken cancellationToken);
}

internal sealed class OrderStoreClient(HttpClient httpClient) : IOrderStoreClient
{
    public async Task<StorefrontOrder[]> GetOrdersAsync(
        string buyerId,
        CancellationToken cancellationToken)
    {
        using HttpRequestMessage request = new(HttpMethod.Get, "api/orders");
        request.Headers.TryAddWithoutValidation("X-Authenticated-User", buyerId);
        using HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<StorefrontOrder[]>(cancellationToken)
            ?? throw new InvalidOperationException("The order service returned an empty response.");
    }
}

internal static class StorefrontUser
{
    public static string? GetBuyerId(ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.NameIdentifier);
}
