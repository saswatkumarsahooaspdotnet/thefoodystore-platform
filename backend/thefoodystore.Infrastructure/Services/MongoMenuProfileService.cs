using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using thefoodystore.Application.DTOs;
using thefoodystore.Application.Interfaces;
using thefoodystore.Infrastructure.Configuration;
using thefoodystore.Infrastructure.Persistence;

namespace thefoodystore.Infrastructure.Services;

public class MongoMenuProfileService : IMenuProfileService
{
    private const string CollectionName = "menu_item_profiles";
    private readonly AppDbContext _db;
    private readonly IMongoCollection<MongoMenuProfileDocument>? _collection;
    private readonly ILogger<MongoMenuProfileService> _logger;

    public MongoMenuProfileService(AppDbContext db, IOptions<MongoDbOptions> options, ILogger<MongoMenuProfileService> logger, IMongoClient? mongoClient = null)
    {
        _db = db;
        _logger = logger;

        if (mongoClient is not null && !string.IsNullOrWhiteSpace(options.Value.DatabaseName))
        {
            var mongoDb = mongoClient.GetDatabase(options.Value.DatabaseName);
            _collection = mongoDb.GetCollection<MongoMenuProfileDocument>(CollectionName);
        }
    }

    public async Task<ServiceResult<MenuItemProfileDto>> GetByMenuItemIdAsync(int menuItemId, CancellationToken cancellationToken = default)
    {
        if (_collection is null)
        {
            return ServiceResult<MenuItemProfileDto>.Fail("MongoDB is not configured.", 503);
        }

        var doc = await _collection
            .Find(d => d.MenuItemId == menuItemId)
            .FirstOrDefaultAsync(cancellationToken);

        return doc is null
            ? ServiceResult<MenuItemProfileDto>.Fail("Menu item profile not found.", 404)
            : ServiceResult<MenuItemProfileDto>.Ok(ToDto(doc));
    }

    public async Task<ServiceResult<MenuItemProfileDto>> UpsertAsync(
        Guid ownerUserId, int restaurantId, int menuItemId, UpsertMenuItemProfileRequest request, CancellationToken cancellationToken = default)
    {
        if (_collection is null)
        {
            return ServiceResult<MenuItemProfileDto>.Fail("MongoDB is not configured.", 503);
        }

        var menuItem = await _db.MenuItems
            .AsNoTracking()
            .Include(m => m.MenuCategory)
            .ThenInclude(c => c.Restaurant)
            .FirstOrDefaultAsync(m => m.Id == menuItemId && m.MenuCategory.RestaurantId == restaurantId, cancellationToken);

        if (menuItem is null)
        {
            return ServiceResult<MenuItemProfileDto>.Fail("Menu item not found for this restaurant.", 404);
        }

        if (menuItem.MenuCategory.Restaurant.OwnerUserId != ownerUserId)
        {
            return ServiceResult<MenuItemProfileDto>.Fail("Forbidden.", 403);
        }

        var indexModel = new CreateIndexModel<MongoMenuProfileDocument>(
            Builders<MongoMenuProfileDocument>.IndexKeys.Ascending(d => d.MenuItemId),
            new CreateIndexOptions { Unique = true });
        await _collection.Indexes.CreateOneAsync(indexModel, cancellationToken: cancellationToken);

        var now = DateTime.UtcNow;
        var update = Builders<MongoMenuProfileDocument>.Update
            .Set(d => d.MenuItemId, menuItemId)
            .Set(d => d.RestaurantId, restaurantId)
            .Set(d => d.PrepTimeMinutes, request.PrepTimeMinutes)
            .Set(d => d.SpiceLevel, request.SpiceLevel.Trim())
            .Set(d => d.Allergens, request.Allergens.Select(a => a.Trim()).Where(a => a.Length > 0).ToList())
            .Set(d => d.CustomizationGroups, request.CustomizationGroups.Select(g => new MongoCustomizationGroup
            {
                Name = g.Name.Trim(),
                IsRequired = g.IsRequired,
                Options = g.Options.Select(o => new MongoCustomizationOption
                {
                    Name = o.Name.Trim(),
                    ExtraPrice = o.ExtraPrice
                }).ToList()
            }).ToList())
            .Set(d => d.UpdatedAtUtc, now);

        var options = new FindOneAndUpdateOptions<MongoMenuProfileDocument>
        {
            IsUpsert = true,
            ReturnDocument = ReturnDocument.After
        };

        var saved = await _collection.FindOneAndUpdateAsync<MongoMenuProfileDocument>(
            d => d.MenuItemId == menuItemId, update, options, cancellationToken);

        _logger.LogInformation("Saved MongoDB profile for MenuItem {MenuItemId}.", menuItemId);
        return ServiceResult<MenuItemProfileDto>.Ok(ToDto(saved));
    }

    private static MenuItemProfileDto ToDto(MongoMenuProfileDocument doc) => new(
        doc.MenuItemId,
        doc.RestaurantId,
        doc.PrepTimeMinutes,
        doc.SpiceLevel,
        doc.Allergens,
        doc.CustomizationGroups.Select(g => new CustomizationGroupDto(
            g.Name,
            g.IsRequired,
            g.Options.Select(o => new CustomizationOptionDto(o.Name, o.ExtraPrice)).ToList())).ToList(),
        doc.UpdatedAtUtc);
}