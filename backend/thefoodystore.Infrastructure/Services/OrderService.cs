using Microsoft.EntityFrameworkCore;
using thefoodystore.Application.DTOs;
using thefoodystore.Application.Interfaces;
using thefoodystore.Domain.Constants;
using thefoodystore.Domain.Entities;
using thefoodystore.Infrastructure.Persistence;

namespace thefoodystore.Infrastructure.Services;

public class OrderService : IOrderService
{
    private const decimal FlatDeliveryFee = 40.00m;
    private const decimal FreeDeliveryThreshold = 500.00m;
    private const decimal TaxRate = 0.05m;

    private readonly AppDbContext _db;

    public OrderService(AppDbContext db) => _db = db;

    public async Task<ServiceResult<OrderDto>> PlaceOrderAsync(Guid customerId, PlaceOrderRequest request, CancellationToken cancellationToken = default)
    {
        var key = request.IdempotencyKey.Trim();

        var existingOrder = await _db.Orders
            .AsNoTracking()
            .Include(o => o.Restaurant)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.CustomerId == customerId && o.IdempotencyKey == key, cancellationToken);

        if (existingOrder is not null)
        {
            return ServiceResult<OrderDto>.Ok(ToDto(existingOrder, existingOrder.Restaurant.Name));
        }

        var address = await _db.Addresses
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == request.AddressId && a.UserId == customerId, cancellationToken);

        if (address is null)
        {
            return ServiceResult<OrderDto>.Fail("Delivery address not found.", 404);
        }

        var restaurant = await _db.Restaurants
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == request.RestaurantId && r.IsActive, cancellationToken);

        if (restaurant is null)
        {
            return ServiceResult<OrderDto>.Fail("Restaurant not found.", 404);
        }

        if (!restaurant.IsOpen)
        {
            return ServiceResult<OrderDto>.Fail("This restaurant is currently closed.", 400);
        }

        var groupedQuantities = request.Items
            .GroupBy(i => i.MenuItemId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

        var menuItemIds = groupedQuantities.Keys.ToList();
        var menuItems = await _db.MenuItems
            .AsNoTracking()
            .Include(m => m.MenuCategory)
            .Where(m => menuItemIds.Contains(m.Id) && m.MenuCategory.RestaurantId == restaurant.Id)
            .ToListAsync(cancellationToken);

        if (menuItems.Count != menuItemIds.Count)
        {
            return ServiceResult<OrderDto>.Fail("One or more menu items do not belong to this restaurant.", 400);
        }

        if (menuItems.Any(m => !m.IsAvailable))
        {
            return ServiceResult<OrderDto>.Fail("One or more selected items are currently out of stock.", 400);
        }

        var orderItems = new List<OrderItem>();
        decimal subtotal = 0m;

        foreach (var item in menuItems)
        {
            var qty = groupedQuantities[item.Id];
            var lineTotal = item.Price * qty;
            subtotal += lineTotal;

            orderItems.Add(new OrderItem
            {
                MenuItemId = item.Id,
                ItemNameSnapshot = item.Name,
                UnitPriceSnapshot = item.Price,
                Quantity = qty,
                LineTotal = lineTotal
            });
        }

        if (subtotal < restaurant.MinimumOrderAmount)
        {
            return ServiceResult<OrderDto>.Fail(
                $"Minimum order amount for {restaurant.Name} is {restaurant.MinimumOrderAmount:0.00}.", 400);
        }

        var deliveryFee = subtotal >= FreeDeliveryThreshold ? 0.00m : FlatDeliveryFee;
        var taxAmount = Math.Round(subtotal * TaxRate, 2, MidpointRounding.AwayFromZero);
        var totalAmount = subtotal + deliveryFee + taxAmount;
        var now = DateTime.UtcNow;

        var order = new Order
        {
            CustomerId = customerId,
            RestaurantId = restaurant.Id,
            IdempotencyKey = key,
            DeliveryAddressSnapshot = $"{address.Label}: {address.Line1}, {address.City} - {address.PostalCode}",
            Status = OrderStatuses.Placed,
            SubtotalAmount = subtotal,
            DeliveryFee = deliveryFee,
            TaxAmount = taxAmount,
            TotalAmount = totalAmount,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            Items = orderItems
        };

        var useTransaction = _db.Database.IsRelational();
        await using var tx = useTransaction ? await _db.Database.BeginTransactionAsync(cancellationToken) : null;

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(cancellationToken);

        if (tx is not null)
        {
            await tx.CommitAsync(cancellationToken);
        }

        return ServiceResult<OrderDto>.Ok(ToDto(order, restaurant.Name));
    }

    public async Task<IReadOnlyList<OrderDto>> GetMyOrdersAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        var orders = await _db.Orders
            .AsNoTracking()
            .Include(o => o.Restaurant)
            .Include(o => o.Items)
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return orders.Select(o => ToDto(o, o.Restaurant.Name)).ToList();
    }

    public async Task<ServiceResult<OrderDto>> GetOrderByIdAsync(Guid customerId, Guid orderId, CancellationToken cancellationToken = default)
    {
        var order = await _db.Orders
            .AsNoTracking()
            .Include(o => o.Restaurant)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.CustomerId == customerId, cancellationToken);

        return order is null
            ? ServiceResult<OrderDto>.Fail("Order not found.", 404)
            : ServiceResult<OrderDto>.Ok(ToDto(order, order.Restaurant.Name));
    }

    private static OrderDto ToDto(Order o, string restaurantName) => new(
        o.Id,
        o.RestaurantId,
        restaurantName,
        o.DeliveryAddressSnapshot,
        o.Status,
        o.SubtotalAmount,
        o.DeliveryFee,
        o.TaxAmount,
        o.TotalAmount,
        o.CreatedAtUtc,
        o.Items.Select(i => new OrderItemDto(i.MenuItemId, i.ItemNameSnapshot, i.UnitPriceSnapshot, i.Quantity, i.LineTotal)).ToList());
}