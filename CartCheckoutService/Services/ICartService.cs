using eStore.CartCheckoutService.Models;

namespace eStore.CartCheckoutService.Services;

internal interface ICartService
{
    Task<CartResponse> GetAsync(string buyerId, CancellationToken cancellationToken);

    Task<CartResponse?> AddItemAsync(
        string buyerId,
        AddCartItemRequest request,
        CancellationToken cancellationToken);

    Task<CartResponse?> UpdateItemAsync(
        string buyerId,
        int catalogItemId,
        int quantity,
        CancellationToken cancellationToken);

    Task<bool> RemoveItemAsync(
        string buyerId,
        int catalogItemId,
        CancellationToken cancellationToken);

    Task ClearAsync(string buyerId, CancellationToken cancellationToken);
}
