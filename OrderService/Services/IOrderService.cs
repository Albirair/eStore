using eStore.OrderService.Models;

namespace eStore.OrderService.Services;

internal interface IOrderService
{
    Task<OrderResponse?> CreateAsync(
        string buyerId,
        CreateOrderRequest request,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<OrderResponse>> GetAllAsync(
        string buyerId,
        CancellationToken cancellationToken);

    Task<OrderResponse?> GetByIdAsync(
        string buyerId,
        Guid orderId,
        CancellationToken cancellationToken);

    Task<CancelOrderResult> CancelAsync(
        string buyerId,
        Guid orderId,
        CancellationToken cancellationToken);
}

internal enum CancelOrderResult
{
    NotFound,
    Conflict,
    Cancelled
}
