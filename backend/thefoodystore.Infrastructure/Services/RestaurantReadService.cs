using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using thefoodystore.Application.DTOs;
using thefoodystore.Application.Interfaces;
using thefoodystore.Infrastructure.Persistence;

namespace thefoodystore.Infrastructure.Services
{
    public class RestaurantReadService : IRestaurantReadService
    {
        private readonly AppDbContext _db;

        public RestaurantReadService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<PagedResult<RestaurantSummaryDto>> GetRestaurantsAsync(string? search, int page = 1, int pageSize = 12, CancellationToken cancellationToken = default)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 50);

            var query = _db.Restaurants.AsNoTracking().Where(r => r.IsActive);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(r => r.Name.Contains(term) || r.City.Contains(term) || r.Cuisine.Name.Contains(term));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query.OrderByDescending(r => r.IsOpen).ThenBy(r => r.Name).Skip((page - 1) * pageSize).Take(pageSize).Select(r => new RestaurantSummaryDto(
                    r.Id, r.Name, r.Slug,  r.Description, r.Cuisine.Name, r.City, r.MinimumOrderAmount, r.IsOpen
                )).ToListAsync(cancellationToken);

            return new PagedResult<RestaurantSummaryDto>(items, page, pageSize, totalCount);
        }
    }
}
