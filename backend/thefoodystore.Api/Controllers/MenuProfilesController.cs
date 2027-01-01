using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using thefoodystore.Application.DTOs;
using thefoodystore.Application.Interfaces;
using thefoodystore.Domain.Constants;

namespace thefoodystore.Api.Controllers;

[ApiController]
public class MenuProfilesController : ControllerBase
{
    private readonly IMenuProfileService _profileService;

    public MenuProfilesController(IMenuProfileService profileService) => _profileService = profileService;

    [HttpGet("api/menu-items/{menuItemId:int}/profile")]
    public async Task<ActionResult<MenuItemProfileDto>> GetProfile(int menuItemId, CancellationToken cancellationToken)
    {
        var result = await _profileService.GetByMenuItemIdAsync(menuItemId, cancellationToken);
        return result.Succeeded
            ? Ok(result.Data)
            : StatusCode(result.StatusCode, new ProblemDetails { Title = result.ErrorMessage, Status = result.StatusCode });
    }

    [Authorize(Roles = RoleNames.RestaurantAdmin)]
    [HttpPut("api/restaurants/{restaurantId:int}/menu/items/{menuItemId:int}/profile")]
    public async Task<ActionResult<MenuItemProfileDto>> UpsertProfile(
        int restaurantId, int menuItemId, [FromBody] UpsertMenuItemProfileRequest request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
        var result = await _profileService.UpsertAsync(userId, restaurantId, menuItemId, request, cancellationToken);
        return result.Succeeded
            ? Ok(result.Data)
            : StatusCode(result.StatusCode, new ProblemDetails { Title = result.ErrorMessage, Status = result.StatusCode });
    }
}