using System.ComponentModel.DataAnnotations;

namespace thefoodystore.Application.DTOs;

public record CustomizationOptionDto(
    [Required, MaxLength(80)] string Name,
    [Range(0, 10000)] decimal ExtraPrice);

public record CustomizationGroupDto(
    [Required, MaxLength(80)] string Name,
    bool IsRequired,
    IReadOnlyList<CustomizationOptionDto> Options);

public record MenuItemProfileDto(
    int MenuItemId,
    int RestaurantId,
    int PrepTimeMinutes,
    string SpiceLevel,
    IReadOnlyList<string> Allergens,
    IReadOnlyList<CustomizationGroupDto> CustomizationGroups,
    DateTime UpdatedAtUtc);

public record UpsertMenuItemProfileRequest(
    [Range(1, 240)] int PrepTimeMinutes,
    [Required, MaxLength(30)] string SpiceLevel,
    IReadOnlyList<string> Allergens,
    IReadOnlyList<CustomizationGroupDto> CustomizationGroups);