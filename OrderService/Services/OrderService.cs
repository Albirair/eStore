using eStore.OrderService.Data;
using eStore.OrderService.Data.Models;
using eStore.OrderService.Models;
using Microsoft.EntityFrameworkCore;

namespace eStore.OrderService.Services;

internal sealed class OrderManagementService(
    OrderDbContext dbContext,
    ICatalogClient catalogClient) : IOrderService
{
    public async Task<OrderResponse?> CreateAsync(
        string buyerId,
        CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        CatalogItemDetails[] catalogItems = await catalogClient.GetItemsAsync(cancellationToken);
        Dictionary<int, CatalogItemDetails> catalogById = catalogItems.ToDictionary(item => item.Id);
        if (request.Items.Any(item => !catalogById.ContainsKey(item.CatalogItemId)))
        {
            return null;
        }

        OrderRecord order = new()
        {
            Id = Guid.NewGuid(),
            BuyerId = buyerId,
            Status = OrderStatus.Submitted,
            CreatedAt = DateTimeOffset.UtcNow,
            Address = new OrderAddressRecord
            {
                Address = request.Address.Address,
                City = request.Address.City,
                State = request.Address.State,
                ZipCode = request.Address.ZipCode,
                Country = request.Address.Country
            },
            Items = request.Items
                .Select(item =>
                {
                    CatalogItemDetails catalogItem = catalogById[item.CatalogItemId];
                    return new OrderItemRecord
                    {
                        CatalogItemId = catalogItem.Id,
                        Name = catalogItem.Name,
                        UnitPrice = catalogItem.Price,
                        Quantity = item.Quantity
                    };
                })
                .ToList()
        };

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(order);
    }

    public async Task<IReadOnlyList<OrderResponse>> GetAllAsync(
        string buyerId,
        CancellationToken cancellationToken)
    {
        OrderRecord[] orders = await dbContext.Orders
            .AsNoTracking()
            .Include(order => order.Items)
            .Where(order => order.BuyerId == buyerId)
            .OrderByDescending(order => order.CreatedAt)
            .ToArrayAsync(cancellationToken);
        return orders.Select(ToResponse).ToArray();
    }

    public async Task<OrderResponse?> GetByIdAsync(
        string buyerId,
        Guid orderId,
        CancellationToken cancellationToken)
    {
        OrderRecord? order = await dbContext.Orders
            .AsNoTracking()
            .Include(record => record.Items)
            .SingleOrDefaultAsync(
                record => record.Id == orderId && record.BuyerId == buyerId,
                cancellationToken);
        return order is null ? null : ToResponse(order);
    }

    public async Task<CancelOrderResult> CancelAsync(
        string buyerId,
        Guid orderId,
        CancellationToken cancellationToken)
    {
        OrderRecord? order = await dbContext.Orders
            .Include(record => record.Items)
            .SingleOrDefaultAsync(
                record => record.Id == orderId && record.BuyerId == buyerId,
                cancellationToken);
        if (order is null)
        {
            return CancelOrderResult.NotFound;
        }

        if (order.Status is not (
            OrderStatus.Submitted
            or OrderStatus.AwaitingValidation
            or OrderStatus.StockConfirmed))
        {
            return CancelOrderResult.Conflict;
        }

        order.Status = OrderStatus.Cancelled;
        await dbContext.SaveChangesAsync(cancellationToken);
        return CancelOrderResult.Cancelled;
    }

    private static OrderResponse ToResponse(OrderRecord order) =>
        new(
            order.Id,
            order.BuyerId,
            order.Status,
            order.CreatedAt,
            order.Items
                .OrderBy(item => item.CatalogItemId)
                .Select(item => new OrderItemResponse(
                    item.CatalogItemId,
                    item.Name,
                    item.UnitPrice,
                    item.Quantity,
                    item.UnitPrice * item.Quantity))
                .ToArray(),
            new OrderAddressResponse(
                order.Address.Address,
                order.Address.City,
                order.Address.State,
                order.Address.ZipCode,
                order.Address.Country));
}
