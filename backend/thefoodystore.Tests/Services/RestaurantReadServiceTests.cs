using Microsoft.EntityFrameworkCore;
using thefoodystore.Domain.Entities;
using thefoodystore.Infrastructure.Persistence;
using thefoodystore.Infrastructure.Services;

namespace thefoodystore.Tests.Services;

public class RestaurantReadServiceTests
{
    private static AppDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetRestaurantsAsync_ReturnsOnlyActiveRestaurants_OrderedByOpenThenName()
    {
        await using var db = CreateInMemoryDbContext();
        var cuisine = new Cuisine { Name = "Indian", Slug = "indian" };
        db.Cuisines.Add(cuisine);
        await db.SaveChangesAsync();

        db.Restaurants.AddRange(
            new Restaurant { Name = "Zeta Bites", Slug = "zeta-bites", City = "Bhubaneswar", CuisineId = cuisine.Id, IsOpen = false, IsActive = true, MinimumOrderAmount = 100m },
            new Restaurant { Name = "Alpha Spice", Slug = "alpha-spice", City = "Bhubaneswar", CuisineId = cuisine.Id, IsOpen = true, IsActive = true, MinimumOrderAmount = 150m },
            new Restaurant { Name = "Hidden Kitchen", Slug = "hidden-kitchen", City = "Bhubaneswar", CuisineId = cuisine.Id, IsOpen = true, IsActive = false, MinimumOrderAmount = 120m }
        );
        await db.SaveChangesAsync();

        var service = new RestaurantReadService(db);

        var result = await service.GetRestaurantsAsync(search: null);

        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal("Alpha Spice", result.Items[0].Name);
        Assert.Equal("Zeta Bites", result.Items[1].Name);
    }

    [Fact]
    public async Task GetRestaurantsAsync_FiltersBySearchTerm()
    {
        await using var db = CreateInMemoryDbContext();
        var italian = new Cuisine { Name = "Italian", Slug = "italian" };
        var indian = new Cuisine { Name = "Indian", Slug = "indian" };
        db.Cuisines.AddRange(italian, indian);
        await db.SaveChangesAsync();

        db.Restaurants.AddRange(
            new Restaurant { Name = "Napoli Oven", Slug = "napoli-oven", City = "Bhubaneswar", CuisineId = italian.Id, IsOpen = true, IsActive = true, MinimumOrderAmount = 199m },
            new Restaurant { Name = "Spice Courtyard", Slug = "spice-courtyard", City = "Cuttack", CuisineId = indian.Id, IsOpen = true, IsActive = true, MinimumOrderAmount = 149m }
        );
        await db.SaveChangesAsync();

        var service = new RestaurantReadService(db);

        var result = await service.GetRestaurantsAsync(search: "Napoli");

        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Items);
        Assert.Equal("Napoli Oven", result.Items[0].Name);
    }

    [Fact]
    public async Task GetRestaurantsAsync_PaginatesCorrectly()
    {
        await using var db = CreateInMemoryDbContext();
        var cuisine = new Cuisine { Name = "Chinese", Slug = "chinese" };
        db.Cuisines.Add(cuisine);
        await db.SaveChangesAsync();

        for (int i = 1; i <= 5; i++)
        {
            db.Restaurants.Add(new Restaurant
            {
                Name = $"Wok Place {i}",
                Slug = $"wok-place-{i}",
                City = "Bhubaneswar",
                CuisineId = cuisine.Id,
                IsOpen = true,
                IsActive = true,
                MinimumOrderAmount = 100m
            });
        }
        await db.SaveChangesAsync();

        var service = new RestaurantReadService(db);

        var page2 = await service.GetRestaurantsAsync(search: null, page: 2, pageSize: 2);

        Assert.Equal(5, page2.TotalCount);
        Assert.Equal(2, page2.Page);
        Assert.Equal(2, page2.Items.Count);
    }
}