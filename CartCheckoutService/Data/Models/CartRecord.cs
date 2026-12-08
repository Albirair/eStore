namespace eStore.CartCheckoutService.Data.Models;

internal sealed class CartRecord
{
    public required string BuyerId { get; set; }
    public List<CartItemRecord> Items { get; set; } = [];
}
