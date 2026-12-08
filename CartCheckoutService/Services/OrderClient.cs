using System.Net.Http.Json;
using eStore.CartCheckoutService.Models;

namespace eStore.CartCheckoutService.Services;

internal sealed class OrderClient(HttpClient httpClient) : IOrderClient
{
    public async Task<Guid> CreateOrderAsync(
        string buyerId,
        IReadOnlyList<CartItemResponse> cartItems,
        CheckoutAddressRequest address,
        CancellationToken cancellationToken)
    {
        using HttpRequestMessage request = new(HttpMethod.Post, "api/orders")
        {
            Content = JsonContent.Create(new CreateOrderRequest(
                cartItems
                    .Select(item => new CreateOrderItemRequest(item.CatalogItemId, item.Quantity))
                    .ToArray(),
                address))
        };
        request.Headers.TryAddWithoutValidation("X-Authenticated-User", buyerId);

        using HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        CreatedOrderResponse? order = await response.Content
            .ReadFromJsonAsync<CreatedOrderResponse>(cancellationToken);
        return order?.Id
            ?? throw new InvalidOperationException("The order service returned an empty response.");
    }

    private sealed record CreateOrderRequest(
        IReadOnlyList<CreateOrderItemRequest> Items,
        CheckoutAddressRequest Address);

    private sealed record CreateOrderItemRequest(int CatalogItemId, int Quantity);

    private sealed record CreatedOrderResponse(Guid Id);
}
