using System;
using System.Collections.Generic;
using System.Text;
using thefoodystore.Application.DTOs;

namespace thefoodystore.Application.Interfaces
{
    public interface IMenuService
    {
        Task<IReadOnlyList<MenuCategoryDto>> GetRestaurantMenuAsync(int restaurantId, CancellationToken cancellationToken = default);
        Task<ServiceResult<MenuCategoryDto>> CreateCategoryAsync(Guid ownerUserId, int restaurantId, CreateMenuCategoryRequest request, CancellationToken cancellationToken = default);
        Task<ServiceResult<MenuItemDto>> CreateItemAsync(Guid ownerUserId, int restaurantId, CreateMenuItemRequest request, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> SetItemAvailabilityAsync(Guid ownerUserId, int restaurantId, int itemId, bool isAvailable, CancellationToken cancellationToken = default);
    }
}
