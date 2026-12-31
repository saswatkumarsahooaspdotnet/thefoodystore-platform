using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using thefoodystore.Application.DTOs;
using thefoodystore.Application.Interfaces;
using thefoodystore.Domain.Entities;
using thefoodystore.Infrastructure.Persistence;

namespace thefoodystore.Infrastructure.Services;

public class RestaurantManagementService : IRestaurantManagementService
{
    private readonly AppDbContext _db;

    public RestaurantManagementService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<CuisineDto>> GetCuisinesAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Cuisines
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .Select(c => new CuisineDto(c.Id, c.Name, c.Slug))
            .ToListAsync(cancellationToken);
    }

    public async Task<ServiceResult<RestaurantDetailDto>> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var restaurant = await _db.Restaurants
            .AsNoTracking()
            .Include(r => r.Cuisine)
            .FirstOrDefaultAsync(r => r.Slug == slug && r.IsActive, cancellationToken);

        if (restaurant is null)
        {
            return ServiceResult<RestaurantDetailDto>.Fail("Restaurant not found.", 404);
        }

        return ServiceResult<RestaurantDetailDto>.Ok(ToDto(restaurant));
    }

    public async Task<IReadOnlyList<RestaurantDetailDto>> GetMyRestaurantsAsync(Guid ownerUserId, CancellationToken cancellationToken = default)
    {
        return await _db.Restaurants
            .AsNoTracking()
            .Include(r => r.Cuisine)
            .Where(r => r.OwnerUserId == ownerUserId)
            .OrderBy(r => r.Name)
            .Select(r => new RestaurantDetailDto(
                r.Id, r.Name, r.Slug, r.Description, r.CuisineId, r.Cuisine.Name, r.City, r.MinimumOrderAmount, r.IsOpen))
            .ToListAsync(cancellationToken);
    }

    public async Task<ServiceResult<RestaurantDetailDto>> CreateRestaurantAsync(Guid ownerUserId, CreateRestaurantRequest request, CancellationToken cancellationToken = default)
    {
        var cuisine = await _db.Cuisines.FirstOrDefaultAsync(c => c.Id == request.CuisineId && c.IsActive, cancellationToken);
        if (cuisine is null)
        {
            return ServiceResult<RestaurantDetailDto>.Fail("Selected cuisine does not exist.", 400);
        }

        var baseSlug = Regex.Replace(request.Name.Trim().ToLowerInvariant(), @"[^a-z0-9]+", "-").Trim('-');
        if (string.IsNullOrEmpty(baseSlug)) baseSlug = "restaurant";

        var slug = baseSlug;
        var suffix = 1;
        while (await _db.Restaurants.AnyAsync(r => r.Slug == slug, cancellationToken))
        {
            slug = $"{baseSlug}-{suffix++}";
        }

        var now = DateTime.UtcNow;
        var restaurant = new Restaurant
        {
            Name = request.Name.Trim(),
            Slug = slug,
            Description = request.Description.Trim(),
            CuisineId = cuisine.Id,
            Cuisine = cuisine,
            City = request.City.Trim(),
            MinimumOrderAmount = request.MinimumOrderAmount,
            OwnerUserId = ownerUserId,
            IsOpen = true,
            IsActive = true,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        _db.Restaurants.Add(restaurant);
        await _db.SaveChangesAsync(cancellationToken);

        return ServiceResult<RestaurantDetailDto>.Ok(ToDto(restaurant));
    }

    public async Task<ServiceResult<RestaurantDetailDto>> UpdateRestaurantAsync(Guid ownerUserId, int restaurantId, UpdateRestaurantRequest request, CancellationToken cancellationToken = default)
    {
        var restaurant = await _db.Restaurants
            .Include(r => r.Cuisine)
            .FirstOrDefaultAsync(r => r.Id == restaurantId, cancellationToken);

        if (restaurant is null)
        {
            return ServiceResult<RestaurantDetailDto>.Fail("Restaurant not found.", 404);
        }

        if (restaurant.OwnerUserId != ownerUserId)
        {
            return ServiceResult<RestaurantDetailDto>.Fail("You do not have permission to manage this restaurant.", 403);
        }

        var cuisine = await _db.Cuisines.FirstOrDefaultAsync(c => c.Id == request.CuisineId && c.IsActive, cancellationToken);
        if (cuisine is null)
        {
            return ServiceResult<RestaurantDetailDto>.Fail("Selected cuisine does not exist.", 400);
        }

        restaurant.Name = request.Name.Trim();
        restaurant.Description = request.Description.Trim();
        restaurant.CuisineId = cuisine.Id;
        restaurant.Cuisine = cuisine;
        restaurant.City = request.City.Trim();
        restaurant.MinimumOrderAmount = request.MinimumOrderAmount;
        restaurant.IsOpen = request.IsOpen;
        restaurant.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);
        return ServiceResult<RestaurantDetailDto>.Ok(ToDto(restaurant));
    }

    private static RestaurantDetailDto ToDto(Restaurant r) => new(
        r.Id, r.Name, r.Slug, r.Description, r.CuisineId, r.Cuisine.Name, r.City, r.MinimumOrderAmount, r.IsOpen);
}