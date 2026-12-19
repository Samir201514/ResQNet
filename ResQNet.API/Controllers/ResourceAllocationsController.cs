using Microsoft.AspNetCore.Mvc;
using ResQNet.BLL.DTOs.ResourceAllocation;
using ResQNet.BLL.Services.Interfaces;

namespace ResQNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResourceAllocationsController : ControllerBase
    {
        private readonly IResourceAllocationService _allocationService;

        public ResourceAllocationsController(IResourceAllocationService allocationService)
        {
            _allocationService = allocationService;
        }

        [HttpPost]
        public async Task<IActionResult> Allocate([FromBody] AllocateResourceDto dto, [FromQuery] string allocatedByUserId, [FromQuery] int organizationId)
        {
            var result = await _allocationService.AllocateAsync(dto, allocatedByUserId, organizationId);
            return CreatedAtAction(nameof(GetByRequestId), new { emergencyRequestId = result.EmergencyRequestId, organizationId }, result);
        }

        [HttpGet("request/{emergencyRequestId}")]
        public async Task<IActionResult> GetByRequestId(int emergencyRequestId, [FromQuery] int organizationId)
        {
            var result = await _allocationService.GetByRequestIdAsync(emergencyRequestId, organizationId);
            if (result == null)
                return NotFound("Allocation not found for this request.");

            return Ok(result);
        }
    }
}