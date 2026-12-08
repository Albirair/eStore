using eStore.Storefront.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
namespace eStore.Storefront.Components.Pages;
[Authorize]
public partial class Orders
{
    private StorefrontOrder[] orders = [];
    private bool isLoading = true;
    private string? errorMessage;
    [Inject]
    private AuthenticationStateProvider AuthenticationStateProvider { get; set; } = default!;
    [Inject]
    private IOrderStoreClient OrderClient { get; set; } = default!;
    protected override async Task OnInitializedAsync()
    {
        try
        {
            var authenticationState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            string? buyerId = StorefrontUser.GetBuyerId(authenticationState.User);
            if (string.IsNullOrWhiteSpace(buyerId))
            {
                errorMessage = "Sign in to view your orders.";
                return;
            }
            orders = await OrderClient.GetOrdersAsync(buyerId, CancellationToken.None);
        }
        catch (HttpRequestException)
        {
            errorMessage = "We couldn't load your orders. Please try again.";
        }
        finally
        {
            isLoading = false;
        }
    }
}