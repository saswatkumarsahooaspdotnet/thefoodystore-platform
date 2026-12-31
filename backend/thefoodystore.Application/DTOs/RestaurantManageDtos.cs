using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace thefoodystore.Application.DTOs
{
    public record CuisineDto(int Id, string Name, string Slug);
    public record RestaurantDetailDto(int Id, string Name, string Slug, string Description, int CuisineId, string CuisineName, string City, decimal MinimumOrderAmount, bool IsOpen);
    public record CreateRestaurantRequest(
    [Required, MaxLength(120)] string Name,
    [MaxLength(500)] string Description,
    [Range(1, int.MaxValue)] int CuisineId,
    [Required, MaxLength(80)] string City,
    [Range(0, 10000)] decimal MinimumOrderAmount);

    public record UpdateRestaurantRequest(
        [Required, MaxLength(120)] string Name,
        [MaxLength(500)] string Description,
        [Range(1, int.MaxValue)] int CuisineId,
        [Required, MaxLength(80)] string City,
        [Range(0, 10000)] decimal MinimumOrderAmount,
        bool IsOpen);
}
