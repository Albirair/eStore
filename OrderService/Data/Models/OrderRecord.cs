using eStore.OrderService.Models;

namespace eStore.OrderService.Data.Models;

internal sealed class OrderRecord
{
    public Guid Id { get; set; }
    public required string BuyerId { get; set; }
    public OrderStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public OrderAddressRecord Address { get; set; } = null!;
    public List<OrderItemRecord> Items { get; set; } = [];
}
