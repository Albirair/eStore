namespace eStore.OrderService.Models;

/// <summary>Describes the fulfillment state of an order.</summary>
public enum OrderStatus
{
    /// <summary>The order was accepted for processing.</summary>
    Submitted,

    /// <summary>The order is being checked.</summary>
    AwaitingValidation,

    /// <summary>Inventory has been confirmed for the order.</summary>
    StockConfirmed,

    /// <summary>Payment for the order has been received.</summary>
    Paid,

    /// <summary>The order has been dispatched.</summary>
    Shipped,

    /// <summary>The order has been cancelled.</summary>
    Cancelled
}
