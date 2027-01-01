using Microsoft.EntityFrameworkCore;
using thefoodystore.Application.DTOs;
using thefoodystore.Domain.Entities;
using thefoodystore.Infrastructure.Persistence;
using thefoodystore.Infrastructure.Services;

namespace thefoodystore.Tests.Services;

public class OrderServiceTests
{
    private static async Task<(AppDbContext Db, Guid CustomerId, int RestaurantId, int AddressId, int MenuItemId)> CreateSeededAsync(bool isOpen = true)
    {
        var db = new AppDbContext(
            new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options);

        var customer = new User { FullName = "Buyer", Email = "buyer@example.com", PasswordHash = "hash" };
        var cuisine = new Cuisine { Name = "Indian", Slug = "indian" };
        db.Users.Add(customer);
        db.Cuisines.Add(cuisine);
        await db.SaveChangesAsync();

        var address = new Address { UserId = customer.Id, Label = "Home", Line1 = "12 MG Road", City = "Bhubaneswar", PostalCode = "751001", IsDefault = true };
        var restaurant = new Restaurant { Name = "Spice Hub", Slug = "spice-hub", City = "Bhubaneswar", CuisineId = cuisine.Id, MinimumOrderAmount = 150m, IsOpen = isOpen, IsActive = true };
        db.Addresses.Add(address);
        db.Restaurants.Add(restaurant);
        await db.SaveChangesAsync();

        var category = new MenuCategory { RestaurantId = restaurant.Id, Name = "Mains" };
        db.MenuCategories.Add(category);
        await db.SaveChangesAsync();

        var item = new MenuItem { MenuCategoryId = category.Id, Name = "Paneer Masala", Price = 200.00m, IsAvailable = true };
        db.MenuItems.Add(item);
        await db.SaveChangesAsync();

        return (db, customer.Id, restaurant.Id, address.Id, item.Id);
    }

    [Fact]
    public async Task PlaceOrderAsync_CalculatesTotals_AndPreservesPriceSnapshot()
    {
        var (db, customerId, restaurantId, addressId, menuItemId) = await CreateSeededAsync();
        await using var _ = db;
        var sut = new OrderService(db);

        var result = await sut.PlaceOrderAsync(customerId, new PlaceOrderRequest(
            restaurantId, addressId, "key-1", [new PlaceOrderItemRequest(menuItemId, 2)]));

        Assert.True(result.Succeeded);
        Assert.Equal(400.00m, result.Data!.SubtotalAmount);
        Assert.Equal(40.00m, result.Data.DeliveryFee);
        Assert.Equal(20.00m, result.Data.TaxAmount);
        Assert.Equal(460.00m, result.Data.TotalAmount);

        var menuItem = await db.MenuItems.FindAsync(menuItemId);
        menuItem!.Price = 350.00m;
        await db.SaveChangesAsync();

        var reloaded = await sut.GetOrderByIdAsync(customerId, result.Data.Id);
        Assert.Equal(200.00m, reloaded.Data!.Items[0].UnitPrice);
    }

    [Fact]
    public async Task PlaceOrderAsync_WithSameIdempotencyKey_DoesNotCreateDuplicateOrder()
    {
        var (db, customerId, restaurantId, addressId, menuItemId) = await CreateSeededAsync();
        await using var _ = db;
        var sut = new OrderService(db);

        var req = new PlaceOrderRequest(restaurantId, addressId, "same-key", [new PlaceOrderItemRequest(menuItemId, 1)]);
        var first = await sut.PlaceOrderAsync(customerId, req);
        var second = await sut.PlaceOrderAsync(customerId, req);

        Assert.True(first.Succeeded);
        Assert.True(second.Succeeded);
        Assert.Equal(first.Data!.Id, second.Data!.Id);
        Assert.Equal(1, await db.Orders.CountAsync());
    }

    [Fact]
    public async Task PlaceOrderAsync_RejectsClosedRestaurant()
    {
        var (db, customerId, restaurantId, addressId, menuItemId) = await CreateSeededAsync(isOpen: false);
        await using var _ = db;
        var sut = new OrderService(db);

        var result = await sut.PlaceOrderAsync(customerId, new PlaceOrderRequest(
            restaurantId, addressId, "closed-key", [new PlaceOrderItemRequest(menuItemId, 1)]));

        Assert.False(result.Succeeded);
        Assert.Equal(400, result.StatusCode);
    }
}