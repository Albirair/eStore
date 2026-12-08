namespace eStore.OrderService.Models;

/// <summary>Represents an order returned by the API.</summary>
public sealed record OrderResponse(
    Guid Id,
    string BuyerId,
    OrderStatus Status,
    DateTimeOffset CreatedAt,
    IReadOnlyList<OrderItemResponse> Items,
    OrderAddressResponse Address);

/// <summary>Represents a catalog item snapshot in an order.</summary>
public sealed record OrderItemResponse(
    int CatalogItemId,
    string Name,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);

/// <summary>Represents the shipping address for an order.</summary>
public sealed record OrderAddressResponse(
    string Address,
    string City,
    string State,
    string ZipCode,
    string Country);
