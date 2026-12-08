namespace eStore.CartCheckoutService.Models;

/// <summary>Represents a buyer's shopping cart.</summary>
public sealed record CartResponse(
    string BuyerId,
    IReadOnlyList<CartItemResponse> Items,
    int TotalItems,
    decimal TotalPrice);

/// <summary>Represents an item in the shopping cart.</summary>
public sealed record CartItemResponse(
    int CatalogItemId,
    string Name,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal,
    string PictureUrl);

/// <summary>Payload for adding an item from the catalog to the cart.</summary>
public sealed record AddCartItemRequest
{
    /// <summary>The ID of the catalog item to add.</summary>
    public required int CatalogItemId { get; init; }

    /// <summary>The number of units to add.</summary>
    public required int Quantity { get; init; }
}

/// <summary>Payload for setting a cart item's quantity.</summary>
public sealed record UpdateCartItemRequest
{
    /// <summary>The new quantity for the cart item.</summary>
    public required int Quantity { get; init; }
}

/// <summary>Payload containing the address to ship an order to.</summary>
public sealed record CheckoutRequest
{
    /// <summary>The shipping address for the order.</summary>
    public required CheckoutAddressRequest Address { get; init; }
}

/// <summary>Shipping address fields for checkout.</summary>
public sealed record CheckoutAddressRequest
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

/// <summary>Identifies the order created during checkout.</summary>
public sealed record CheckoutResponse(Guid OrderId);
