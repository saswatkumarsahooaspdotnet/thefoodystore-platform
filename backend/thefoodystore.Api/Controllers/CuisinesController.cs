using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using thefoodystore.Application.DTOs;
using thefoodystore.Application.Interfaces;

namespace thefoodystore.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CuisinesController : ControllerBase
    {
        private readonly IRestaurantManagementService _service;

        public CuisinesController(IRestaurantManagementService service)
                {
            _service = service;
                }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<CuisineDto>>> GetAll(CancellationToken cancellationToken)
        {
            return Ok(await _service.GetCuisinesAsync(cancellationToken));
        }
    }
}
