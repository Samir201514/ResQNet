using Microsoft.AspNetCore.Mvc;
using ResQNet.BLL.DTOs.ResourceAllocation;
using ResQNet.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ResQNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ResourceAllocationsController : ControllerBase
    {
        private readonly IResourceAllocationService _allocationService;

        public ResourceAllocationsController(IResourceAllocationService allocationService)
        {
            _allocationService = allocationService;
        }

        [HttpPost]
        public async Task<IActionResult> Allocate(
            [FromBody] AllocateResourceDto dto,
            [FromQuery] int organizationId)
        {
            var allocatedByUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(allocatedByUserId))
                return Unauthorized();

            var result = await _allocationService.AllocateAsync(
                dto, allocatedByUserId, organizationId);

            return CreatedAtAction(
                nameof(GetByRequestId),
                new { emergencyRequestId = result.EmergencyRequestId, organizationId },
                result);
        }

        [HttpGet("request/{emergencyRequestId}")]
        public async Task<IActionResult> GetByRequestId(
            int emergencyRequestId,
            [FromQuery] int organizationId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var result = await _allocationService.GetByRequestIdAsync(
                emergencyRequestId, userId, organizationId);

            if (result == null)
                return NotFound("Allocation not found for this request.");

            return Ok(result);
        }
    }
}