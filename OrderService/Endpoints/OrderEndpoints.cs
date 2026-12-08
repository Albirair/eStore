using eStore.OrderService.Models;
using eStore.OrderService.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace eStore.OrderService.Endpoints;

internal static class OrderEndpoints
{
    private const string AuthenticatedUserHeader = "X-Authenticated-User";

    public static WebApplication MapOrderEndpoints(this WebApplication app)
    {
        RouteGroupBuilder orders = app.MapGroup("/api/orders")
            .WithTags("Orders")
            .AddEndpointFilter(async (context, next) =>
            {
                string? buyerId = context.HttpContext.Request.Headers[AuthenticatedUserHeader]
                    .FirstOrDefault();
                return string.IsNullOrWhiteSpace(buyerId)
                    ? TypedResults.Unauthorized()
                    : await next(context);
            });

        orders.MapGet("/", async Task<Ok<IReadOnlyList<OrderResponse>>> (
            HttpContext httpContext,
            IOrderService orderService,
            CancellationToken cancellationToken) =>
            TypedResults.Ok(await orderService.GetAllAsync(
                GetBuyerId(httpContext),
                cancellationToken)))
            .WithName("GetOrders")
            .WithSummary("List the authenticated buyer's orders")
            .WithDescription("Returns all orders belonging to the authenticated buyer.")
            .Produces<IReadOnlyList<OrderResponse>>(StatusCodes.Status200OK);

        orders.MapGet("/{id:guid}", async Task<Results<Ok<OrderResponse>, NotFound>> (
            Guid id,
            HttpContext httpContext,
            IOrderService orderService,
            CancellationToken cancellationToken) =>
        {
            OrderResponse? order = await orderService.GetByIdAsync(
                GetBuyerId(httpContext),
                id,
                cancellationToken);
            return order is null ? TypedResults.NotFound() : TypedResults.Ok(order);
        })
            .WithName("GetOrderById")
            .WithSummary("Get an order by ID")
            .WithDescription("Returns an order belonging to the authenticated buyer.")
            .Produces<OrderResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        orders.MapPost("/", async Task<Results<
            Created<OrderResponse>,
            BadRequest<ProblemDetails>>> (
            CreateOrderRequest request,
            HttpContext httpContext,
            IOrderService orderService,
            CancellationToken cancellationToken) =>
        {
            if (request.Items is null
                || request.Items.Count == 0
                || request.Items.Any(item =>
                    item is null || item.CatalogItemId <= 0 || item.Quantity <= 0)
                || request.Items.Select(item => item.CatalogItemId).Distinct().Count()
                    != request.Items.Count
                || !HasValidAddress(request.Address))
            {
                return TypedResults.BadRequest(new ProblemDetails
                {
                    Title = "Invalid order",
                    Detail = "Provide valid, distinct catalog items and a complete shipping address."
                });
            }

            OrderResponse? order = await orderService.CreateAsync(
                GetBuyerId(httpContext),
                request,
                cancellationToken);
            return order is null
                ? TypedResults.BadRequest(new ProblemDetails
                {
                    Title = "Unknown catalog item",
                    Detail = "One or more catalog item IDs do not exist."
                })
                : TypedResults.Created($"/api/orders/{order.Id}", order);
        })
            .WithName("CreateOrder")
            .WithSummary("Create an order")
            .WithDescription("Creates an order for the authenticated buyer from catalog item IDs.")
            .Produces<OrderResponse>(StatusCodes.Status201Created)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);

        orders.MapPost("/{id:guid}/cancel", async Task<Results<
            Ok<OrderResponse>,
            NotFound,
            Conflict<ProblemDetails>>> (
            Guid id,
            HttpContext httpContext,
            IOrderService orderService,
            CancellationToken cancellationToken) =>
        {
            string buyerId = GetBuyerId(httpContext);
            CancelOrderResult result = await orderService.CancelAsync(
                buyerId,
                id,
                cancellationToken);
            switch (result)
            {
                case CancelOrderResult.NotFound:
                    return TypedResults.NotFound();
                case CancelOrderResult.Conflict:
                    return TypedResults.Conflict(new ProblemDetails
                    {
                        Title = "Order cannot be cancelled",
                        Detail = "Only orders not yet paid or shipped can be cancelled."
                    });
                case CancelOrderResult.Cancelled:
                    OrderResponse? cancelledOrder = await orderService.GetByIdAsync(
                        buyerId,
                        id,
                        cancellationToken);
                    return cancelledOrder is null
                        ? TypedResults.NotFound()
                        : TypedResults.Ok(cancelledOrder);
                default:
                    throw new InvalidOperationException("The order cancellation result is not supported.");
            }
        })
            .WithName("CancelOrder")
            .WithSummary("Cancel an order")
            .WithDescription("Cancels an order belonging to the authenticated buyer before payment.")
            .Produces<OrderResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces<ProblemDetails>(StatusCodes.Status409Conflict);

        return app;
    }

    private static string GetBuyerId(HttpContext httpContext) =>
        httpContext.Request.Headers[AuthenticatedUserHeader].First()!;

    private static bool HasValidAddress(CreateOrderAddressRequest? address) =>
        address is not null
        && !string.IsNullOrWhiteSpace(address.Address)
        && address.Address.Length <= 300
        && !string.IsNullOrWhiteSpace(address.City)
        && address.City.Length <= 100
        && !string.IsNullOrWhiteSpace(address.State)
        && address.State.Length <= 100
        && !string.IsNullOrWhiteSpace(address.ZipCode)
        && address.ZipCode.Length <= 20
        && !string.IsNullOrWhiteSpace(address.Country)
        && address.Country.Length <= 100;
}
