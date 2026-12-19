using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResQNet.API.Authorization;
using ResQNet.BLL.DTOs.Disasters;
using ResQNet.BLL.Interfaces;

namespace ResQNet.API.Controllers
{
    [ApiController]
    [Route("api/disasters")]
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

        [Authorize]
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
                await organizationContext.GetAuthorizedOrganizationIdAsync(disaster.OrganizationId);
            }

            return Ok(disaster);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(
            int organizationId,
            [FromBody] CreateDisasterDto dto,
            [FromServices] IOrganizationContext organizationContext)
        {
            await organizationContext.GetAuthorizedOrganizationIdAsync(organizationId);

            try
            {
                var result = await _service.CreateAsync(dto, organizationId);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.Id },
                    result);
            }
            catch (InvalidOperationException)
            {
                return BadRequest("Disaster could not be created.");
            }
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            int organizationId,
            [FromBody] UpdateDisasterDto dto,
            [FromServices] IOrganizationContext organizationContext)
        {
            await organizationContext.GetAuthorizedOrganizationIdAsync(organizationId);

            try
            {
                var updated = await _service.UpdateAsync(id, dto, organizationId);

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

        [Authorize]
        [HttpPost("{id:int}/publish")]
        public async Task<IActionResult> Publish(
            int id,
            int organizationId,
            [FromServices] IOrganizationContext organizationContext)
        {
            await organizationContext.GetAuthorizedOrganizationIdAsync(organizationId, coordinatorOnly: true);

            try
            {
                var published = await _service.PublishAsync(id, organizationId);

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