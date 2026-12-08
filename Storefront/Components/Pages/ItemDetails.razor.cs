using eStore.Storefront.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
namespace eStore.Storefront.Components.Pages;
public partial class ItemDetails
{
    [Parameter]
    public int Id { get; set; }
    private CatalogItem? item;
    private bool isLoading = true;
    private bool isAdding;
    private string? errorMessage;
    private string? actionError;
    [Inject]
    private AuthenticationStateProvider AuthenticationStateProvider { get; set; } = default!;
    [Inject]
    private ICartStoreClient CartClient { get; set; } = default!;
    [Inject]
    private NavigationManager NavigationManager { get; set; } = default!;
    [Inject]
    private ICatalogStoreClient CatalogClient { get; set; } = default!;
    protected override async Task OnParametersSetAsync()
    {
        isLoading = true;
        errorMessage = null;
        try
        {
            item = (await CatalogClient.GetItemsAsync(CancellationToken.None))
                .SingleOrDefault(product => product.Id == Id);
        }
        catch (HttpRequestException)
        {
            errorMessage = "The catalog is temporarily unavailable. Please try again later.";
        }
        finally
        {
            isLoading = false;
        }
    }
    private async Task AddToCart()
    {
        isAdding = true;
        actionError = null;
        try
        {
            var authenticationState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            string? buyerId = StorefrontUser.GetBuyerId(authenticationState.User);
            if (string.IsNullOrWhiteSpace(buyerId) || item is null)
            {
                LogInToPurchase();
                return;
            }
            await CartClient.AddItemAsync(buyerId, item.Id, 1, CancellationToken.None);
            NavigationManager.NavigateTo("/cart");
        }
        catch (HttpRequestException)
        {
            actionError = "We couldn't add this product to your cart. Please try again.";
        }
        finally
        {
            isAdding = false;
        }
    }
    private void LogInToPurchase() =>
            NavigationManager.NavigateTo(
                $"/Account/Login?returnUrl={Uri.EscapeDataString(NavigationManager.Uri)}",
                forceLoad: true);
}
