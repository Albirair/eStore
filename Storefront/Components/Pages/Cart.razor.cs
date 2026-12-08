using eStore.Storefront.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
namespace eStore.Storefront.Components.Pages;
[Authorize]
public partial class Cart
{
    private CartSnapshot? cart;
    private bool isLoading = true;
    private string? errorMessage;
    [Inject]
    private AuthenticationStateProvider AuthenticationStateProvider { get; set; } = default!;
    [Inject]
    private ICartStoreClient CartClient { get; set; } = default!;
    protected override async Task OnInitializedAsync() => await LoadCartAsync();

    private async Task LoadCartAsync()
    {
        try
        {
            var authenticationState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            string? buyerId = StorefrontUser.GetBuyerId(authenticationState.User);
            if (string.IsNullOrWhiteSpace(buyerId))
            {
                errorMessage = "Sign in to view your cart.";
                return;
            }

            cart = await CartClient.GetAsync(buyerId, CancellationToken.None);
        }
        catch (HttpRequestException)
        {
            errorMessage = "We couldn't load your cart. Please try again.";
        }
        finally
        {
            isLoading = false;
        }
    }

    private async Task UpdateQuantity(CartItem item, ChangeEventArgs args)
    {
        if (!int.TryParse(args.Value?.ToString(), out int quantity) || quantity <= 0)
        {
            errorMessage = "Quantity must be a positive number.";
            return;
        }

        errorMessage = null;
        try
        {
            string? buyerId = await GetBuyerIdAsync();
            if (buyerId is not null)
            {
                cart = await CartClient.UpdateItemAsync(
                    buyerId,
                    item.CatalogItemId,
                    quantity,
                    CancellationToken.None);
            }
        }
        catch (HttpRequestException)
        {
            errorMessage = "We couldn't update that quantity. Please try again.";
        }
    }

    private async Task RemoveItem(int catalogItemId)
    {
        errorMessage = null;
        try
        {
            string? buyerId = await GetBuyerIdAsync();
            if (buyerId is not null)
            {
                await CartClient.RemoveItemAsync(buyerId, catalogItemId, CancellationToken.None);
                cart = await CartClient.GetAsync(buyerId, CancellationToken.None);
            }
        }
        catch (HttpRequestException)
        {
            errorMessage = "We couldn't remove that item. Please try again.";
        }
    }

    private async Task<string?> GetBuyerIdAsync()
    {
        var authenticationState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
        return StorefrontUser.GetBuyerId(authenticationState.User);
    }
}
