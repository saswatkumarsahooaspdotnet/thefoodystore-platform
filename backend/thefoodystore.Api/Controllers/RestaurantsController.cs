using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using thefoodystore.Application.DTOs;
using thefoodystore.Application.Interfaces;
using thefoodystore.Domain.Constants;

namespace thefoodystore.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantsController : ControllerBase
    {
        private readonly IRestaurantReadService _restaurantReadService;
        private readonly IRestaurantManagementService _managementService;

        public RestaurantsController(IRestaurantReadService restaurantReadService, IRestaurantManagementService managementService)
        {
            _restaurantReadService = restaurantReadService;
            _managementService = managementService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<RestaurantSummaryDto>>> GetAll([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 12, CancellationToken cancellationToken = default)
        {
            var result = await _restaurantReadService.GetRestaurantsAsync(search, page, pageSize, cancellationToken);

            return Ok(result);
        }
        [HttpGet("{slug}")]
        public async Task<ActionResult<RestaurantDetailDto>> GetBySlug(string slug, CancellationToken cancellationToken)
        {
            var result = await _managementService.GetBySlugAsync(slug, cancellationToken);
            return result.Succeeded ? Ok(result.Data) : StatusCode(result.StatusCode, new ProblemDetails { Title = result.ErrorMessage, Status = result.StatusCode });
        }

        [Authorize(Roles = RoleNames.RestaurantAdmin)]
        [HttpGet("mine")]
        public async Task<ActionResult<IReadOnlyList<RestaurantDetailDto>>> GetMine(CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
            return Ok(await _managementService.GetMyRestaurantsAsync(userId, cancellationToken));
        }

        [Authorize(Roles = RoleNames.RestaurantAdmin)]
        [HttpPost]
        public async Task<ActionResult<RestaurantDetailDto>> Create([FromBody] CreateRestaurantRequest request, CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
            var result = await _managementService.CreateRestaurantAsync(userId, request, cancellationToken);
            return result.Succeeded ? Ok(result.Data) : StatusCode(result.StatusCode, new ProblemDetails { Title = result.ErrorMessage, Status = result.StatusCode });
        }

        [Authorize(Roles = RoleNames.RestaurantAdmin)]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<RestaurantDetailDto>> Update(int id, [FromBody] UpdateRestaurantRequest request, CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
            var result = await _managementService.UpdateRestaurantAsync(userId, id, request, cancellationToken);
            return result.Succeeded ? Ok(result.Data) : StatusCode(result.StatusCode, new ProblemDetails { Title = result.ErrorMessage, Status = result.StatusCode });
        }
    }
}
