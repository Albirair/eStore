using System.ComponentModel.DataAnnotations;
using eStore.Storefront.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
namespace eStore.Storefront.Components.Pages;
[Authorize]
public partial class Checkout
{
    private CartSnapshot? cart;
    private ShippingAddressForm shippingAddress = new();
    private bool isLoading = true;
    private bool isSubmitting;
    private string? errorMessage;
    [Inject]
    private AuthenticationStateProvider AuthenticationStateProvider { get; set; } = default!;
    [Inject]
    private ICartStoreClient CartClient { get; set; } = default!;
    [Inject]
    private NavigationManager NavigationManager { get; set; } = default!;
    protected override async Task OnInitializedAsync()
    {
        try
        {
            string? buyerId = await GetBuyerIdAsync();
            if (buyerId is not null)
            {
                cart = await CartClient.GetAsync(buyerId, CancellationToken.None);
            }
        }
        catch (HttpRequestException)
        {
            errorMessage = "We couldn't load checkout. Please try again.";
        }
        finally
        {
            isLoading = false;
        }
    }

    private async Task PlaceOrder()
    {
        if (cart is null || cart.Items.Count == 0)
        {
            errorMessage = "Add at least one item before placing an order.";
            return;
        }

        isSubmitting = true;
        errorMessage = null;
        try
        {
            string? buyerId = await GetBuyerIdAsync();
            if (buyerId is null)
            {
                errorMessage = "Sign in to place your order.";
                return;
            }

            await CartClient.CheckoutAsync(
                buyerId,
                new CheckoutAddress(
                    shippingAddress.Address,
                    shippingAddress.City,
                    shippingAddress.State,
                    shippingAddress.ZipCode,
                    shippingAddress.Country),
                CancellationToken.None);
            NavigationManager.NavigateTo("/orders");
        }
        catch (HttpRequestException)
        {
            errorMessage = "We couldn't place your order. Please review your cart and try again.";
        }
        finally
        {
            isSubmitting = false;
        }
    }

    private async Task<string?> GetBuyerIdAsync()
    {
        var authenticationState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
        return StorefrontUser.GetBuyerId(authenticationState.User);
    }

    private sealed class ShippingAddressForm
    {
        [Required, StringLength(300)]
        public string Address { get; set; } = "Boulevard Plaza Tower 1, Downtown Dubai";

        [Required, StringLength(100)]
        public string City { get; set; } = "Dubai";

        [Required, StringLength(100)]
        public string State { get; set; } = "Dubai";

        [Required, StringLength(20)]
        public string ZipCode { get; set; } = "00000";

        [Required, StringLength(100)]
        public string Country { get; set; } = "United Arab Emirates";
    }
}
