using eStore.CartCheckoutService.Models;

namespace eStore.CartCheckoutService.Services;

internal interface ICheckoutService
{
    Task<CheckoutResponse?> CheckoutAsync(
        string buyerId,
        CheckoutRequest request,
        CancellationToken cancellationToken);
}
