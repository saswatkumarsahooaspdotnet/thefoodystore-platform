using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using thefoodystore.Application.DTOs;
using thefoodystore.Domain.Entities;
using thefoodystore.Infrastructure.Persistence;
using thefoodystore.Infrastructure.Services;

namespace thefoodystore.Tests.Services;

public class MenuServiceTests
{
    private static AppDbContext CreateDb() => new(
        new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private static IDistributedCache CreateCache() =>
        new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));

    [Fact]
    public async Task OwnerCanAddCategoryItemAndToggleAvailability_NonOwnerGetsForbidden()
    {
        await using var db = CreateDb();
        var owner = Guid.NewGuid();
        var intruder = Guid.NewGuid();

        var cuisine = new Cuisine { Name = "Indian", Slug = "indian" };
        db.Cuisines.Add(cuisine);
        await db.SaveChangesAsync();

        var restaurant = new Restaurant
        {
            Name = "Test Kitchen",
            Slug = "test-kitchen",
            City = "Bhubaneswar",
            CuisineId = cuisine.Id,
            OwnerUserId = owner,
            MinimumOrderAmount = 100m
        };
        db.Restaurants.Add(restaurant);
        await db.SaveChangesAsync();

        var sut = new MenuService(db, CreateCache(), NullLogger<MenuService>.Instance);

        var cat = await sut.CreateCategoryAsync(owner, restaurant.Id, new CreateMenuCategoryRequest("Starters", 1));
        Assert.True(cat.Succeeded);

        var item = await sut.CreateItemAsync(owner, restaurant.Id, new CreateMenuItemRequest(cat.Data!.Id, "Paneer Tikka", "Grilled paneer", 220m, true));
        Assert.True(item.Succeeded);

        var toggle = await sut.SetItemAvailabilityAsync(owner, restaurant.Id, item.Data!.Id, false);
        Assert.True(toggle.Succeeded);

        var forbidden = await sut.CreateCategoryAsync(intruder, restaurant.Id, new CreateMenuCategoryRequest("Hacked", 2));
        Assert.False(forbidden.Succeeded);
        Assert.Equal(403, forbidden.StatusCode);

        var menu = await sut.GetRestaurantMenuAsync(restaurant.Id);
        Assert.Single(menu);
        Assert.False(menu[0].Items[0].IsAvailable);
    }
}