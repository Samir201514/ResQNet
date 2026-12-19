using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResQNet.API.Authorization;
using ResQNet.BLL.DTOs.Disasters;
using ResQNet.BLL.Services.Interfaces;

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
                var organizationId = await organizationContext
                    .GetAuthorizedOrganizationIdAsync();

                if (organizationId != disaster.OrganizationId)
                    return Forbid();
            }

            return Ok(disaster);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateDisasterDto dto,
            [FromServices] IOrganizationContext organizationContext)
        {
            var organizationId = await organizationContext
                .GetAuthorizedOrganizationIdAsync();

            if (organizationId == null)
                return Forbid();

            try
            {
                var result = await _service.CreateAsync(
                    dto, organizationId.Value);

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
            [FromBody] UpdateDisasterDto dto,
            [FromServices] IOrganizationContext organizationContext)
        {
            var organizationId = await organizationContext
                .GetAuthorizedOrganizationIdAsync();

            if (organizationId == null)
                return Forbid();

            try
            {
                var updated = await _service.UpdateAsync(
                    id, dto, organizationId.Value);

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
            [FromServices] IOrganizationContext organizationContext)
        {
            var organizationId = await organizationContext
                .GetAuthorizedOrganizationIdAsync();

            if (organizationId == null)
                return Forbid();

            try
            {
                var published = await _service.PublishAsync(
                    id, organizationId.Value);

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