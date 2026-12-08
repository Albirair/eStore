namespace eStore.CartCheckoutService.Data.Models;

internal sealed class CartItemRecord
{
    public int Id { get; set; }
    public required string BuyerId { get; set; }
    public CartRecord Cart { get; set; } = null!;
    public int CatalogItemId { get; set; }
    public required string Name { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public required string PictureUrl { get; set; }
}
