namespace eStore.OrderService.Models;

/// <summary>Payload for creating an order from catalog item IDs and quantities.</summary>
public sealed record CreateOrderRequest
{
    /// <summary>The catalog items and quantities to order.</summary>
    public required List<CreateOrderItemRequest> Items { get; init; }

    /// <summary>The shipping address for the order.</summary>
    public required CreateOrderAddressRequest Address { get; init; }
}

/// <summary>A catalog item and quantity included in an order request.</summary>
public sealed record CreateOrderItemRequest
{
    /// <summary>The ID of an item in the catalog.</summary>
    public required int CatalogItemId { get; init; }

    /// <summary>The number of units to order.</summary>
    public required int Quantity { get; init; }
}

/// <summary>Shipping address fields for an order.</summary>
public sealed record CreateOrderAddressRequest
{
    /// <summary>Street address and building details.</summary>
    public required string Address { get; init; }

    /// <summary>City or locality.</summary>
    public required string City { get; init; }

    /// <summary>State, province, or emirate.</summary>
    public required string State { get; init; }

    /// <summary>Postal or ZIP code.</summary>
    public required string ZipCode { get; init; }

    /// <summary>Country name.</summary>
    public required string Country { get; init; }
}
