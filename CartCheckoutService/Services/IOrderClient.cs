using eStore.CartCheckoutService.Models;

namespace eStore.CartCheckoutService.Services;

internal interface IOrderClient
{
    Task<Guid> CreateOrderAsync(
        string buyerId,
        IReadOnlyList<CartItemResponse> cartItems,
        CheckoutAddressRequest address,
        CancellationToken cancellationToken);
}
