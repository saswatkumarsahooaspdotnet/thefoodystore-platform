using System;
using System.Collections.Generic;
using System.Text;
using thefoodystore.Application.DTOs;

namespace thefoodystore.Application.Interfaces
{
    public interface IMenuProfileService
    {
        Task<ServiceResult<MenuItemProfileDto>> GetByMenuItemIdAsync(int menuItemId, CancellationToken cancellationToken = default);
        Task<ServiceResult<MenuItemProfileDto>> UpsertAsync(Guid ownerUserId, int restaurantId, int menuItemId, UpsertMenuItemProfileRequest request, CancellationToken cancellationToken = default);
    }
}
