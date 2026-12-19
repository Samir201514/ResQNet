using Microsoft.AspNetCore.Mvc;
using ResQNet.BLL.Services.Interfaces;

namespace ResQNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeliveriesController : ControllerBase
    {
        private readonly IDeliveryService _deliveryService;

        public DeliveriesController(IDeliveryService deliveryService)
        {
            _deliveryService = deliveryService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, [FromQuery] int organizationId)
        {
            var result = await _deliveryService.GetByIdAsync(id, organizationId);
            if (result == null)
                return NotFound("Delivery not found.");

            return Ok(result);
        }

        [HttpPut("{id}/confirm")]
        public async Task<IActionResult> ConfirmDelivery(int id, [FromQuery] string? deliveryNote, [FromQuery] int organizationId)
        {
            var result = await _deliveryService.ConfirmDeliveryAsync(id, deliveryNote, organizationId);
            return Ok(result);
        }
    }
}