using eStore.CartCheckoutService.Models;
using eStore.CartCheckoutService.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace eStore.CartCheckoutService.Endpoints;

internal static class CartEndpoints
{
    private const string AuthenticatedUserHeader = "X-Authenticated-User";

    public static WebApplication MapCartEndpoints(this WebApplication app)
    {
        RouteGroupBuilder cart = app.MapGroup("/api/cart")
            .WithTags("Cart")
            .AddEndpointFilter(RequireAuthenticatedBuyer);

        cart.MapGet("/", async Task<Ok<CartResponse>> (
            HttpContext httpContext,
            ICartService cartService,
            CancellationToken cancellationToken) =>
            TypedResults.Ok(await cartService.GetAsync(
                GetBuyerId(httpContext),
                cancellationToken)))
            .WithName("GetCart")
            .WithSummary("Get the authenticated buyer's cart")
            .WithDescription("Returns the cart items, quantities, and total for the authenticated buyer.")
            .Produces<CartResponse>(StatusCodes.Status200OK);

        cart.MapPost("/items", async Task<Results<Ok<CartResponse>, BadRequest<ProblemDetails>>> (
            AddCartItemRequest request,
            HttpContext httpContext,
            ICartService cartService,
            CancellationToken cancellationToken) =>
        {
            if (request.CatalogItemId <= 0 || request.Quantity <= 0)
            {
                return TypedResults.BadRequest(new ProblemDetails
                {
                    Title = "Invalid cart item",
                    Detail = "A positive catalog item ID and quantity are required."
                });
            }

            CartResponse? updatedCart = await cartService.AddItemAsync(
                GetBuyerId(httpContext),
                request,
                cancellationToken);
            return updatedCart is null
                ? TypedResults.BadRequest(new ProblemDetails
                {
                    Title = "Unknown catalog item",
                    Detail = "The catalog item does not exist or its quantity exceeds the supported range."
                })
                : TypedResults.Ok(updatedCart);
        })
            .WithName("AddCartItem")
            .WithSummary("Add a catalog item to the cart")
            .WithDescription("Adds the requested quantity of a catalog item to the authenticated buyer's cart.")
            .Produces<CartResponse>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);

        cart.MapPut("/items/{catalogItemId:int}", async Task<Results<
            Ok<CartResponse>,
            BadRequest<ProblemDetails>,
            NotFound>> (
            int catalogItemId,
            UpdateCartItemRequest request,
            HttpContext httpContext,
            ICartService cartService,
            CancellationToken cancellationToken) =>
        {
            if (catalogItemId <= 0 || request.Quantity <= 0)
            {
                return TypedResults.BadRequest(new ProblemDetails
                {
                    Title = "Invalid cart item",
                    Detail = "A positive catalog item ID and quantity are required."
                });
            }

            CartResponse? updatedCart = await cartService.UpdateItemAsync(
                GetBuyerId(httpContext),
                catalogItemId,
                request.Quantity,
                cancellationToken);
            return updatedCart is null
                ? TypedResults.NotFound()
                : TypedResults.Ok(updatedCart);
        })
            .WithName("UpdateCartItem")
            .WithSummary("Update a cart item's quantity")
            .Produces<CartResponse>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);

        cart.MapDelete("/items/{catalogItemId:int}", async Task<Results<NoContent, NotFound>> (
            int catalogItemId,
            HttpContext httpContext,
            ICartService cartService,
            CancellationToken cancellationToken) =>
            await cartService.RemoveItemAsync(
                GetBuyerId(httpContext),
                catalogItemId,
                cancellationToken)
                ? TypedResults.NoContent()
                : TypedResults.NotFound())
            .WithName("RemoveCartItem")
            .WithSummary("Remove an item from the cart")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        cart.MapDelete("/", async Task<NoContent> (
            HttpContext httpContext,
            ICartService cartService,
            CancellationToken cancellationToken) =>
        {
            await cartService.ClearAsync(GetBuyerId(httpContext), cancellationToken);
            return TypedResults.NoContent();
        })
            .WithName("ClearCart")
            .WithSummary("Clear the cart")
            .Produces(StatusCodes.Status204NoContent);

        app.MapPost("/api/checkout", async Task<Results<
            Created<CheckoutResponse>,
            BadRequest<ProblemDetails>,
            Conflict<ProblemDetails>>> (
            CheckoutRequest request,
            HttpContext httpContext,
            ICheckoutService checkoutService,
            CancellationToken cancellationToken) =>
        {
            string buyerId = GetBuyerId(httpContext);
            if (!HasValidAddress(request.Address))
            {
                return TypedResults.BadRequest(new ProblemDetails
                {
                    Title = "Invalid shipping address",
                    Detail = "Enter an address, city, state, ZIP code, and country."
                });
            }

            CheckoutResponse? checkout = await checkoutService.CheckoutAsync(
                buyerId,
                request,
                cancellationToken);
            return checkout is null
                ? TypedResults.Conflict(new ProblemDetails
                {
                    Title = "Cart is empty",
                    Detail = "Add at least one item before placing an order."
                })
                : TypedResults.Created($"/api/orders/{checkout.OrderId}", checkout);
        })
            .AddEndpointFilter(RequireAuthenticatedBuyer)
            .WithTags("Checkout")
            .WithName("Checkout")
            .WithSummary("Place an order from the cart")
            .WithDescription("Creates a Submitted order for the authenticated buyer and clears the cart.")
            .Produces<CheckoutResponse>(StatusCodes.Status201Created)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .Produces<ProblemDetails>(StatusCodes.Status409Conflict);

        return app;
    }

    private static ValueTask<object?> RequireAuthenticatedBuyer(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        string? buyerId = context.HttpContext.Request.Headers[AuthenticatedUserHeader]
            .FirstOrDefault();
        return string.IsNullOrWhiteSpace(buyerId)
            ? ValueTask.FromResult<object?>(TypedResults.Unauthorized())
            : next(context);
    }

    private static bool HasValidAddress(CheckoutAddressRequest? address) =>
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

    private static string GetBuyerId(HttpContext httpContext) =>
        httpContext.Request.Headers[AuthenticatedUserHeader].First()!;
}
