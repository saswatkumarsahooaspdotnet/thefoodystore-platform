using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using thefoodystore.Application.DTOs;
using thefoodystore.Application.Interfaces;

namespace thefoodystore.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantsController : ControllerBase
    {
        private readonly IRestaurantReadService _restaurantReadService;

        public RestaurantsController(IRestaurantReadService restaurantReadService)
        {
            _restaurantReadService = restaurantReadService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<RestaurantSummaryDto>>> GetAll([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 12, CancellationToken cancellationToken = default)
        {
            var result = await _restaurantReadService.GetRestaurantsAsync(search, page, pageSize, cancellationToken);

            return Ok(result);
        }
    }
}
