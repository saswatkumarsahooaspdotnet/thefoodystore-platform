using System;
using System.Collections.Generic;
using System.Text;
using thefoodystore.Application.DTOs;

namespace thefoodystore.Application.Interfaces
{
    public interface IRestaurantReadService
    {
        Task<PagedResult<RestaurantSummaryDto>> GetRestaurantsAsync(string? search,int page = 1, int pageSize = 12, CancellationToken cancellationToken = default);
    }
}
