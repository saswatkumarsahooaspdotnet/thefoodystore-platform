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

        if (!await db.Cuisines.AnyAsync(cancellationToken))
        {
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

        if (!await db.MenuCategories.AnyAsync(cancellationToken))
        {
            var spice = await db.Restaurants.FirstOrDefaultAsync(r => r.Slug == "spice-courtyard", cancellationToken);
            var napoli = await db.Restaurants.FirstOrDefaultAsync(r => r.Slug == "napoli-oven", cancellationToken);

            if (spice is not null)
            {
                var mains = new MenuCategory { RestaurantId = spice.Id, Name = "Main Course", DisplayOrder = 1, CreatedAtUtc = DateTime.UtcNow };
                var breads = new MenuCategory { RestaurantId = spice.Id, Name = "Breads", DisplayOrder = 2, CreatedAtUtc = DateTime.UtcNow };
                db.MenuCategories.AddRange(mains, breads);
                await db.SaveChangesAsync(cancellationToken);

                db.MenuItems.AddRange(
                    new MenuItem { MenuCategoryId = mains.Id, Name = "Paneer Butter Masala", Description = "Cottage cheese in rich tomato gravy", Price = 240.00m, IsVegetarian = true, IsAvailable = true },
                    new MenuItem { MenuCategoryId = mains.Id, Name = "Chicken Dum Biryani", Description = "Slow-cooked basmati rice with spices", Price = 290.00m, IsVegetarian = false, IsAvailable = true },
                    new MenuItem { MenuCategoryId = breads.Id, Name = "Garlic Naan", Description = "Tandoor-baked flatbread with garlic butter", Price = 65.00m, IsVegetarian = true, IsAvailable = true }
                );
            }

            if (napoli is not null)
            {
                var pizzas = new MenuCategory { RestaurantId = napoli.Id, Name = "Wood-Fired Pizzas", DisplayOrder = 1, CreatedAtUtc = DateTime.UtcNow };
                db.MenuCategories.Add(pizzas);
                await db.SaveChangesAsync(cancellationToken);

                db.MenuItems.AddRange(
                    new MenuItem { MenuCategoryId = pizzas.Id, Name = "Margherita Classic", Description = "San Marzano tomato, fresh mozzarella, basil", Price = 320.00m, IsVegetarian = true, IsAvailable = true },
                    new MenuItem { MenuCategoryId = pizzas.Id, Name = "Pepperoni Feast", Description = "Crispy pepperoni with aged mozzarella", Price = 410.00m, IsVegetarian = false, IsAvailable = true }
                );
            }

            await db.SaveChangesAsync(cancellationToken);
        }
    }
}