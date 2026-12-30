namespace thefoodystore.Application.DTOs;

public record RestaurantSummaryDto(
    int Id,
    string Name,
    string Slug,
    string Description,
    string CuisineName,
    string City,
    decimal MinimumOrderAmount,
    bool IsOpen);

public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount);