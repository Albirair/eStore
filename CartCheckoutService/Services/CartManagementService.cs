using eStore.CartCheckoutService.Data;
using eStore.CartCheckoutService.Data.Models;
using eStore.CartCheckoutService.Models;
using Microsoft.EntityFrameworkCore;

namespace eStore.CartCheckoutService.Services;

internal sealed class CartManagementService(
    CartDbContext dbContext,
    ICatalogClient catalogClient) : ICartService
{
    public async Task<CartResponse> GetAsync(
        string buyerId,
        CancellationToken cancellationToken)
    {
        CartRecord? cart = await dbContext.Carts
            .AsNoTracking()
            .Include(record => record.Items)
            .SingleOrDefaultAsync(record => record.BuyerId == buyerId, cancellationToken);
        return cart is null ? EmptyCart(buyerId) : ToResponse(cart);
    }

    public async Task<CartResponse?> AddItemAsync(
        string buyerId,
        AddCartItemRequest request,
        CancellationToken cancellationToken)
    {
        CatalogItemDetails[] catalogItems = await catalogClient.GetItemsAsync(cancellationToken);
        CatalogItemDetails? catalogItem = catalogItems.SingleOrDefault(item =>
            item.Id == request.CatalogItemId);
        if (catalogItem is null)
        {
            return null;
        }

        CartRecord? cart = await dbContext.Carts
            .Include(record => record.Items)
            .SingleOrDefaultAsync(record => record.BuyerId == buyerId, cancellationToken);
        if (cart is null)
        {
            cart = new CartRecord { BuyerId = buyerId };
            dbContext.Carts.Add(cart);
        }

        CartItemRecord? cartItem = cart.Items.SingleOrDefault(item =>
            item.CatalogItemId == catalogItem.Id);
        if (cartItem is null)
        {
            cartItem = new CartItemRecord
            {
                BuyerId = buyerId,
                CatalogItemId = catalogItem.Id,
                Name = catalogItem.Name,
                UnitPrice = catalogItem.Price,
                Quantity = request.Quantity,
                PictureUrl = GetPictureUrl(catalogItem.PictureFileName)
            };
            cart.Items.Add(cartItem);
        }
        else
        {
            if (cartItem.Quantity > int.MaxValue - request.Quantity)
            {
                return null;
            }

            cartItem.Quantity += request.Quantity;
            cartItem.Name = catalogItem.Name;
            cartItem.UnitPrice = catalogItem.Price;
            cartItem.PictureUrl = GetPictureUrl(catalogItem.PictureFileName);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(cart);
    }

    public async Task<CartResponse?> UpdateItemAsync(
        string buyerId,
        int catalogItemId,
        int quantity,
        CancellationToken cancellationToken)
    {
        CartRecord? cart = await dbContext.Carts
            .Include(record => record.Items)
            .SingleOrDefaultAsync(record => record.BuyerId == buyerId, cancellationToken);
        CartItemRecord? cartItem = cart?.Items.SingleOrDefault(item =>
            item.CatalogItemId == catalogItemId);
        if (cart is null || cartItem is null)
        {
            return null;
        }

        cartItem.Quantity = quantity;
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(cart);
    }

    public async Task<bool> RemoveItemAsync(
        string buyerId,
        int catalogItemId,
        CancellationToken cancellationToken)
    {
        CartItemRecord? cartItem = await dbContext.Items.SingleOrDefaultAsync(
            item => item.BuyerId == buyerId && item.CatalogItemId == catalogItemId,
            cancellationToken);
        if (cartItem is null)
        {
            return false;
        }

        dbContext.Items.Remove(cartItem);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task ClearAsync(string buyerId, CancellationToken cancellationToken)
    {
        CartItemRecord[] items = await dbContext.Items
            .Where(item => item.BuyerId == buyerId)
            .ToArrayAsync(cancellationToken);
        dbContext.Items.RemoveRange(items);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static CartResponse EmptyCart(string buyerId) =>
        new(buyerId, [], 0, 0m);

    private static CartResponse ToResponse(CartRecord cart)
    {
        CartItemResponse[] items = cart.Items
            .OrderBy(item => item.Name)
            .Select(item => new CartItemResponse(
                item.CatalogItemId,
                item.Name,
                item.UnitPrice,
                item.Quantity,
                item.UnitPrice * item.Quantity,
                item.PictureUrl))
            .ToArray();
        return new CartResponse(
            cart.BuyerId,
            items,
            items.Sum(item => item.Quantity),
            items.Sum(item => item.LineTotal));
    }

    private static string GetPictureUrl(string pictureFileName) =>
        $"/api/catalog/images/{Uri.EscapeDataString(pictureFileName)}";
}
