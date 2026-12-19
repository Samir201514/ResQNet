using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResQNet.API.Authorization;
using ResQNet.BLL.DTOs.Disasters;
using ResQNet.BLL.Interfaces;
using System.Security.Claims;

namespace ResQNet.API.Controllers
{
    [ApiController]
    [Route("api/disasters")]
    [Authorize]
    public class DisastersController : ControllerBase
    {
        private readonly IDisasterService _service;

        public DisastersController(IDisasterService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetPublished()
        {
            var disasters = await _service.GetPublishedAsync();

            return Ok(disasters);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            int id,
            [FromServices] IOrganizationContext organizationContext)
        {
            var disaster = await _service.GetByIdAsync(id);

            if (disaster == null)
                return NotFound();

            if (!disaster.IsPublished)
            {
                await organizationContext.GetAuthorizedOrganizationIdAsync(
                    disaster.OrganizationId);
            }

            return Ok(disaster);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            int organizationId,
            [FromBody] CreateDisasterDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            try
            {
                var result = await _service.CreateAsync(dto, userId, organizationId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.Id },
                    result);
            }
            catch (InvalidOperationException)
            {
                return BadRequest("Disaster could not be created.");
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            int organizationId,
            [FromBody] UpdateDisasterDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            try
            {
                var updated = await _service.UpdateAsync(id, dto, userId, organizationId);

                if (!updated)
                    return NotFound();

                return NoContent();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException)
            {
                return BadRequest("Disaster could not be updated.");
            }
        }

        [HttpPost("{id:int}/publish")]
        public async Task<IActionResult> Publish(int id, int organizationId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            try
            {
                var published = await _service.PublishAsync(id, userId, organizationId);

                if (!published)
                    return NotFound();

                return NoContent();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException)
            {
                return BadRequest("Disaster could not be published.");
            }
        }
    }
}