using eStore.CartCheckoutService.Models;

namespace eStore.CartCheckoutService.Services;

internal sealed class CheckoutService(
    ICartService cartService,
    IOrderClient orderClient) : ICheckoutService
{
    public async Task<CheckoutResponse?> CheckoutAsync(
        string buyerId,
        CheckoutRequest request,
        CancellationToken cancellationToken)
    {
        CartResponse cart = await cartService.GetAsync(buyerId, cancellationToken);
        if (cart.Items.Count == 0)
        {
            return null;
        }

        Guid orderId = await orderClient.CreateOrderAsync(
            buyerId,
            cart.Items,
            request.Address,
            cancellationToken);
        await cartService.ClearAsync(buyerId, cancellationToken);
        return new CheckoutResponse(orderId);
    }
}
