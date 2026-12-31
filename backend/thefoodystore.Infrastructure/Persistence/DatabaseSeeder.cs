using Microsoft.EntityFrameworkCore;
using thefoodystore.Domain.Constants;
using thefoodystore.Domain.Entities;

namespace thefoodystore.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext db, CancellationToken cancellationToken = default)
    {
        foreach (var roleName in RoleNames.All)
        {
            if (!await db.Roles.AnyAsync(r => r.Name == roleName, cancellationToken))
            {
                db.Roles.Add(new Role { Name = roleName });
            }
        }
        await db.SaveChangesAsync(cancellationToken);

        if (await db.Cuisines.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = DateTime.UtcNow;

        var indian = new Cuisine { Name = "Indian", Slug = "indian", IsActive = true, CreatedAtUtc = now };
        var italian = new Cuisine { Name = "Italian", Slug = "italian", IsActive = true, CreatedAtUtc = now };
        var chinese = new Cuisine { Name = "Chinese", Slug = "chinese", IsActive = true, CreatedAtUtc = now };
        var bakery = new Cuisine { Name = "Bakery & Desserts", Slug = "bakery-desserts", IsActive = true, CreatedAtUtc = now };

        db.Cuisines.AddRange(indian, italian, chinese, bakery);
        await db.SaveChangesAsync(cancellationToken);

        db.Restaurants.AddRange(
            new Restaurant
            {
                Name = "Spice Courtyard",
                Slug = "spice-courtyard",
                Description = "Classic North Indian curries, biryanis, and tandoor breads.",
                CuisineId = indian.Id,
                City = "Bhubaneswar",
                MinimumOrderAmount = 149.00m,
                IsOpen = true,
                IsActive = true,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            },
            new Restaurant
            {
                Name = "Napoli Oven",
                Slug = "napoli-oven",
                Description = "Wood-fired pizzas, fresh pastas, and garlic knots.",
                CuisineId = italian.Id,
                City = "Bhubaneswar",
                MinimumOrderAmount = 199.00m,
                IsOpen = true,
                IsActive = true,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            },
            new Restaurant
            {
                Name = "Wok & Bamboo",
                Slug = "wok-and-bamboo",
                Description = "Hand-tossed noodles, dim sum, and stir-fried bowls.",
                CuisineId = chinese.Id,
                City = "Cuttack",
                MinimumOrderAmount = 129.00m,
                IsOpen = true,
                IsActive = true,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            },
            new Restaurant
            {
                Name = "Crumb & Crackle",
                Slug = "crumb-and-crackle",
                Description = "Artisan pastries, brownies, and celebration cakes.",
                CuisineId = bakery.Id,
                City = "Bhubaneswar",
                MinimumOrderAmount = 99.00m,
                IsOpen = false,
                IsActive = true,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            });

        await db.SaveChangesAsync(cancellationToken);
    }
}