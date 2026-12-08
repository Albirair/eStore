namespace eStore.OrderService.Models;

/// <summary>Represents an order returned by the API.</summary>
public sealed record OrderResponse(
    Guid Id,
    string BuyerId,
    OrderStatus Status,
    DateTimeOffset CreatedAt,
    IReadOnlyList<OrderItemResponse> Items);

/// <summary>Represents a catalog item snapshot in an order.</summary>
public sealed record OrderItemResponse(
    int CatalogItemId,
    string Name,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);
