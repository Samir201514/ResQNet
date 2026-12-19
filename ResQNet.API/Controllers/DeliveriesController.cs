using Microsoft.AspNetCore.Mvc;
using ResQNet.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ResQNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DeliveriesController : ControllerBase
    {
        private readonly IDeliveryService _deliveryService;

        public DeliveriesController(IDeliveryService deliveryService)
        {
            _deliveryService = deliveryService;
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            int id,
            [FromQuery] int organizationId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var result = await _deliveryService.GetByIdAsync(
                id, organizationId, userId);

            if (result == null)
                return NotFound("Delivery not found.");

            return Ok(result);
        }

        [HttpPut("{id:int}/confirm")]
        public async Task<IActionResult> ConfirmDelivery(int id, [FromQuery] string? deliveryNote, [FromQuery] int organizationId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var result = await _deliveryService.ConfirmDeliveryAsync(
                id, deliveryNote, organizationId, userId);

            return Ok(result);
        }
    }
}