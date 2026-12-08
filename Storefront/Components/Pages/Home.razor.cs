using eStore.Storefront.Services;
using Microsoft.AspNetCore.Components;
namespace eStore.Storefront.Components.Pages;
public partial class Home
{
    private const int PageSize = 12;

    private CatalogItem[] allItems = [];
    private IReadOnlyList<CatalogItem> filteredItems = [];
    private IReadOnlyList<string> brands = [];
    private IReadOnlyList<string> types = [];
    private string selectedBrand = string.Empty;
    private string selectedType = string.Empty;
    private int currentPage = 1;
    private bool isLoading = true;
    private string? errorMessage;
    [Inject]
    private ICatalogStoreClient CatalogClient { get; set; } = default!;
    private int pageCount => Math.Max(1, (int)Math.Ceiling(filteredItems.Count / (double)PageSize));
    private IEnumerable<CatalogItem> CurrentPageItems =>
        filteredItems.Skip((currentPage - 1) * PageSize).Take(PageSize);

    protected override async Task OnInitializedAsync()
    {
        try
        {
            allItems = await CatalogClient.GetItemsAsync(CancellationToken.None);
            brands = allItems.Select(item => item.Brand).Distinct().Order().ToArray();
            types = allItems.Select(item => item.Type).Distinct().Order().ToArray();
            ApplyFilters();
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

    private Task OnFiltersChanged(CatalogFilterSelection selection)
    {
        selectedBrand = selection.Brand;
        selectedType = selection.Type;
        currentPage = 1;
        ApplyFilters();
        return Task.CompletedTask;
    }

    private void ApplyFilters()
    {
        filteredItems = allItems
            .Where(item => string.IsNullOrEmpty(selectedBrand) || item.Brand == selectedBrand)
            .Where(item => string.IsNullOrEmpty(selectedType) || item.Type == selectedType)
            .ToArray();
        currentPage = Math.Clamp(currentPage, 1, pageCount);
    }

    private void PreviousPage() => currentPage = Math.Max(1, currentPage - 1);
    private void NextPage() => currentPage = Math.Min(pageCount, currentPage + 1);
}
