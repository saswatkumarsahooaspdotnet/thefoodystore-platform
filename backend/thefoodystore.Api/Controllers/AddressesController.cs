using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using thefoodystore.Application.DTOs;
using thefoodystore.Application.Interfaces;

namespace thefoodystore.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AddressesController : ControllerBase
    {
        private readonly IAddressService _addressService;

        public AddressesController(IAddressService addressService)
                {
            _addressService = addressService;
                }
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<AddressDto>>> GetMine(CancellationToken cancellationToken)
        {
            if(!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }

            return Ok(await _addressService.GetMyAddressesAsync(userId, cancellationToken));
        }

        [HttpPost]
        public async Task<ActionResult<AddressDto>> Create([FromBody] CreateAddressRequest request, CancellationToken cancellationToken)
        {
            if(!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }
            var result = await _addressService.CreateAddressAsync(userId, request, cancellationToken);
            return result.Succeeded ? Ok(result.Data) : StatusCode(result.StatusCode, new ProblemDetails { Title = result.ErrorMessage, Status = result.StatusCode });
        }
        [HttpPatch("{id:int}/default")]
        public async Task<IActionResult> SetDefault(int id, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }
            var result = await _addressService.SetDefaultAsync(userId, id, cancellationToken);
            return result.Succeeded ? NoContent() : StatusCode(result.StatusCode, new ProblemDetails { Title = result.ErrorMessage, Status = result.StatusCode });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var userId))
            {
                return Unauthorized();
            }
            var result = await _addressService.DeleteAddressAsync(userId, id, cancellationToken);
            return result.Succeeded ? NoContent() : StatusCode(result.StatusCode, new ProblemDetails { Title = result.ErrorMessage, Status = result.StatusCode });
        }
        private bool TryGetUserId(out Guid userId)
        {
            return Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
        }
    }
}
