namespace eStore.OrderService.Data.Models;

internal sealed class OrderItemRecord
{
    public int Id { get; set; }
    public Guid OrderId { get; set; }
    public OrderRecord Order { get; set; } = null!;
    public int CatalogItemId { get; set; }
    public required string Name { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}
