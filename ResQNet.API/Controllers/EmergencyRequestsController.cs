using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResQNet.API.Authorization;
using ResQNet.BLL.DTOs.EmergencyRequests;
using ResQNet.BLL.Interfaces;
using System.Security.Claims;

namespace ResQNet.API.Controllers
{
    [ApiController]
    [Route("api/emergency-requests")]
    [Authorize]
    public class EmergencyRequestsController : ControllerBase
    {
        private readonly IEmergencyRequestService _service;
        private readonly IOrganizationContext _organizationContext;

        public EmergencyRequestsController(
            IEmergencyRequestService service,
            IOrganizationContext organizationContext)
        {
            _service = service;
            _organizationContext = organizationContext;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEmergencyRequestDto dto)
        {
            var requesterId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(requesterId))
                return Unauthorized();

            try
            {
                var result = await _service.CreateAsync(dto, requesterId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.Id },
                    result);
            }
            catch (InvalidOperationException)
            {
                return BadRequest("Invalid emergency request.");
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, [FromQuery] int organizationId)
        {
            var requesterId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(requesterId))
                return Unauthorized();

            try
            {
                var authorizedOrganizationId = await _organizationContext
                    .GetAuthorizedOrganizationIdAsync(organizationId);

                var result = await _service.GetByIdAsync(
                    id, requesterId, authorizedOrganizationId);

                if (result == null)
                    return NotFound();

                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpGet("my-requests")]
        public async Task<IActionResult> GetMyRequests()
        {
            var requesterId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(requesterId))
                return Unauthorized();

            var result = await _service
                .GetMyRequestsAsync(requesterId);

            return Ok(result);
        }

        [HttpPost("{id:int}/verify")]
        public async Task<IActionResult> Verify(
            int id,
            [FromQuery] int organizationId)
        {
            try
            {
                var authorizedOrganizationId = await _organizationContext
                    .GetAuthorizedOrganizationIdAsync(organizationId, coordinatorOnly: true);

                var verified = await _service.VerifyAsync(
                    id, authorizedOrganizationId);

                if (!verified)
                    return NotFound();

                return NoContent();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException)
            {
                return BadRequest("Request cannot be verified.");
            }
        }

        [HttpPost("{id:int}/assign")]
        public async Task<IActionResult> Assign(
            int id,
            [FromQuery] int organizationId,
            [FromBody] AssignResponderDto dto)
        {
            var assignedById = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(assignedById))
                return Unauthorized();

            try
            {
                var authorizedOrganizationId = await _organizationContext
                    .GetAuthorizedOrganizationIdAsync(
                        organizationId,
                        coordinatorOnly: true);

                var assigned = await _service.AssignAsync(
                    id,
                    dto,
                    assignedById,
                    authorizedOrganizationId);

                if (!assigned)
                    return NotFound();

                return NoContent();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException)
            {
                return BadRequest("Request cannot be assigned.");
            }
        }
    }
}