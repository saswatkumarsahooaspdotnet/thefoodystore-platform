using System;
using System.Collections.Generic;
using System.Text;
using thefoodystore.Application.DTOs;

namespace thefoodystore.Application.Interfaces
{
    public interface IRestaurantManagementService
    {
        Task<IReadOnlyList<CuisineDto>> GetCuisinesAsync(CancellationToken cancellationToken = default);
        Task<ServiceResult<RestaurantDetailDto>> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<RestaurantDetailDto>> GetMyRestaurantsAsync(Guid ownerUserId, CancellationToken cancellationToken = default);
        Task<ServiceResult<RestaurantDetailDto>> CreateRestaurantAsync(Guid ownerUserId, CreateRestaurantRequest request, CancellationToken cancellationToken = default);
        Task<ServiceResult<RestaurantDetailDto>> UpdateRestaurantAsync(Guid ownerUserId, int restaurantId, UpdateRestaurantRequest request, CancellationToken cancellationToken = default);
    }
}
