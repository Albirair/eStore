namespace eStore.OrderService.Models;

/// <summary>Payload for creating an order from catalog item IDs and quantities.</summary>
public sealed record CreateOrderRequest
{
    /// <summary>The catalog items and quantities to order.</summary>
    public required List<CreateOrderItemRequest> Items { get; init; }
}

/// <summary>A catalog item and quantity included in an order request.</summary>
public sealed record CreateOrderItemRequest
{
    /// <summary>The ID of an item in the catalog.</summary>
    public required int CatalogItemId { get; init; }

    /// <summary>The number of units to order.</summary>
    public required int Quantity { get; init; }
}
