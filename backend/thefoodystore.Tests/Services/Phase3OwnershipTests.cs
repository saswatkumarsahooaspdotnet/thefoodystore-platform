using Microsoft.EntityFrameworkCore;
using thefoodystore.Application.DTOs;
using thefoodystore.Domain.Entities;
using thefoodystore.Infrastructure.Persistence;
using thefoodystore.Infrastructure.Services;

namespace thefoodystore.Tests.Services;

public class Phase3OwnershipTests
{
    private static AppDbContext CreateDb() => new(
        new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    [Fact]
    public async Task AddressService_PreventsUserFromDeletingAnotherUsersAddress()
    {
        await using var db = CreateDb();
        var userA = Guid.NewGuid();
        var userB = Guid.NewGuid();
        var sut = new AddressService(db);

        var created = await sut.CreateAddressAsync(userA, new CreateAddressRequest("Home", "12 MG Road", "Bhubaneswar", "751001", true));
        var deleteAttempt = await sut.DeleteAddressAsync(userB, created.Data!.Id);

        Assert.False(deleteAttempt.Succeeded);
        Assert.Equal(404, deleteAttempt.StatusCode);
    }

    [Fact]
    public async Task RestaurantManagementService_PreventsNonOwnerFromUpdatingRestaurant()
    {
        await using var db = CreateDb();
        var cuisine = new Cuisine { Name = "Indian", Slug = "indian", IsActive = true };
        db.Cuisines.Add(cuisine);
        await db.SaveChangesAsync();

        var ownerA = Guid.NewGuid();
        var ownerB = Guid.NewGuid();
        var sut = new RestaurantManagementService(db);

        var created = await sut.CreateRestaurantAsync(ownerA, new CreateRestaurantRequest("A Kitchen", "Good food", cuisine.Id, "Bhubaneswar", 100m));
        var forbiddenUpdate = await sut.UpdateRestaurantAsync(ownerB, created.Data!.Id, new UpdateRestaurantRequest("Hacked", "Nope", cuisine.Id, "Bhubaneswar", 50m, false));

        Assert.False(forbiddenUpdate.Succeeded);
        Assert.Equal(403, forbiddenUpdate.StatusCode);
    }
}