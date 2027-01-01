using System.ComponentModel.DataAnnotations;

namespace thefoodystore.Application.DTOs;

public record MenuItemDto(
    int Id,
    int MenuCategoryId,
    string Name,
    string Description,
    decimal Price,
    bool IsVegetarian,
    bool IsAvailable);

public record MenuCategoryDto(
    int Id,
    string Name,
    int DisplayOrder,
    IReadOnlyList<MenuItemDto> Items);

public record CreateMenuCategoryRequest(
    [Required, MaxLength(80)] string Name,
    [Range(0, 1000)] int DisplayOrder = 1);

public record CreateMenuItemRequest(
    [Range(1, int.MaxValue)] int MenuCategoryId,
    [Required, MaxLength(120)] string Name,
    [MaxLength(400)] string Description,
    [Range(1, 50000)] decimal Price,
    bool IsVegetarian = true);

public record ToggleAvailabilityRequest(bool IsAvailable);