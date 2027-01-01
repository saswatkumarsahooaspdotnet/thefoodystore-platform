using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using thefoodystore.Application.DTOs;
using thefoodystore.Application.Interfaces;
using thefoodystore.Domain.Constants;

namespace thefoodystore.Api.Controllers;

[ApiController]
[Route("api/restaurants/{restaurantId:int}/menu")]
public class MenusController : ControllerBase
{
    private readonly IMenuService _menuService;

    public MenusController(IMenuService menuService) => _menuService = menuService;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MenuCategoryDto>>> GetMenu(int restaurantId, CancellationToken cancellationToken)
        => Ok(await _menuService.GetRestaurantMenuAsync(restaurantId, cancellationToken));

    [Authorize(Roles = RoleNames.RestaurantAdmin)]
    [HttpPost("categories")]
    public async Task<ActionResult<MenuCategoryDto>> CreateCategory(int restaurantId, [FromBody] CreateMenuCategoryRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var result = await _menuService.CreateCategoryAsync(userId, restaurantId, request, cancellationToken);
        return result.Succeeded ? Ok(result.Data) : StatusCode(result.StatusCode, new ProblemDetails { Title = result.ErrorMessage, Status = result.StatusCode });
    }

    [Authorize(Roles = RoleNames.RestaurantAdmin)]
    [HttpPost("items")]
    public async Task<ActionResult<MenuItemDto>> CreateItem(int restaurantId, [FromBody] CreateMenuItemRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var result = await _menuService.CreateItemAsync(userId, restaurantId, request, cancellationToken);
        return result.Succeeded ? Ok(result.Data) : StatusCode(result.StatusCode, new ProblemDetails { Title = result.ErrorMessage, Status = result.StatusCode });
    }

    [Authorize(Roles = RoleNames.RestaurantAdmin)]
    [HttpPatch("items/{itemId:int}/availability")]
    public async Task<IActionResult> SetAvailability(int restaurantId, int itemId, [FromBody] ToggleAvailabilityRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var result = await _menuService.SetItemAvailabilityAsync(userId, restaurantId, itemId, request.IsAvailable, cancellationToken);
        return result.Succeeded ? NoContent() : StatusCode(result.StatusCode, new ProblemDetails { Title = result.ErrorMessage, Status = result.StatusCode });
    }

    private bool TryGetUserId(out Guid userId)
        => Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
}