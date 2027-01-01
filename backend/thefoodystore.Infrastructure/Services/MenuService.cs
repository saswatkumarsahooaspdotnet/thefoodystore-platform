using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using thefoodystore.Application.DTOs;
using thefoodystore.Application.Interfaces;
using thefoodystore.Domain.Entities;
using thefoodystore.Infrastructure.Persistence;

namespace thefoodystore.Infrastructure.Services
{
    public class MenuService : IMenuService
    {
        private readonly AppDbContext _db;

        public MenuService(AppDbContext db)
                {
            _db = db;
                }
        public async Task<ServiceResult<MenuCategoryDto>> CreateCategoryAsync(Guid ownerUserId, int restaurantId, CreateMenuCategoryRequest request, CancellationToken cancellationToken = default)
        {
            var restaurant = await _db.Restaurants.FirstOrDefaultAsync(r => r.Id == restaurantId, cancellationToken);
            if (restaurant is null) return ServiceResult<MenuCategoryDto>.Fail("Restaurant not found.", 404);
            if (restaurant.OwnerUserId != ownerUserId) return ServiceResult<MenuCategoryDto>.Fail("Forbidden.", 403);

            var category = new MenuCategory
            {
                RestaurantId = restaurantId,
                Name = request.Name.Trim(),
                DisplayOrder = request.DisplayOrder,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };

            _db.MenuCategories.Add(category);
            await _db.SaveChangesAsync(cancellationToken);

            return ServiceResult<MenuCategoryDto>.Ok(new MenuCategoryDto(category.Id, category.Name, category.DisplayOrder, []));
        }

        public async Task<ServiceResult<MenuItemDto>> CreateItemAsync(Guid ownerUserId, int restaurantId, CreateMenuItemRequest request, CancellationToken cancellationToken = default)
        {
            var category = await _db.MenuCategories
            .Include(c => c.Restaurant)
            .FirstOrDefaultAsync(c => c.Id == request.MenuCategoryId && c.RestaurantId == restaurantId, cancellationToken);

            if (category is null) return ServiceResult<MenuItemDto>.Fail("Menu category not found for this restaurant.", 404);
            if (category.Restaurant.OwnerUserId != ownerUserId) return ServiceResult<MenuItemDto>.Fail("Forbidden.", 403);

            var now = DateTime.UtcNow;
            var item = new MenuItem
            {
                MenuCategoryId = category.Id,
                Name = request.Name.Trim(),
                Description = request.Description.Trim(),
                Price = request.Price,
                IsVegetarian = request.IsVegetarian,
                IsAvailable = true,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            };

            _db.MenuItems.Add(item);
            await _db.SaveChangesAsync(cancellationToken);

            return ServiceResult<MenuItemDto>.Ok(new MenuItemDto(
                item.Id, item.MenuCategoryId, item.Name, item.Description, item.Price, item.IsVegetarian, item.IsAvailable));
        }

        public async Task<IReadOnlyList<MenuCategoryDto>> GetRestaurantMenuAsync(int restaurantId, CancellationToken cancellationToken = default)
        {
            return await _db.MenuCategories.AsNoTracking().Where(c => c.RestaurantId == restaurantId && c.IsActive).OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name).Select(c => new MenuCategoryDto(c.Id,
                c.Name,
                c.DisplayOrder,
                c.Items
                    .OrderBy(i => i.Name)
                    .Select(i => new MenuItemDto(
                        i.Id, i.MenuCategoryId, i.Name, i.Description, i.Price, i.IsVegetarian, i.IsAvailable))
                    .ToList())).ToListAsync(cancellationToken);
        }

        public async Task<ServiceResult<bool>> SetItemAvailabilityAsync(Guid ownerUserId, int restaurantId, int itemId, bool isAvailable, CancellationToken cancellationToken = default)
        {
            var item = await _db.MenuItems
            .Include(i => i.MenuCategory)
            .ThenInclude(c => c.Restaurant)
            .FirstOrDefaultAsync(i => i.Id == itemId && i.MenuCategory.RestaurantId == restaurantId, cancellationToken);

            if (item is null) return ServiceResult<bool>.Fail("Menu item not found.", 404);
            if (item.MenuCategory.Restaurant.OwnerUserId != ownerUserId) return ServiceResult<bool>.Fail("Forbidden.", 403);

            item.IsAvailable = isAvailable;
            item.UpdatedAtUtc = DateTime.UtcNow;
            await _db.SaveChangesAsync(cancellationToken);

            return ServiceResult<bool>.Ok(true);
        }
    }
}
