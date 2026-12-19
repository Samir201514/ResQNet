using Microsoft.AspNetCore.Mvc;
using ResQNet.BLL.DTOs.ResourceItem;
using ResQNet.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ResQNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ResourceItemsController : ControllerBase
    {
        private readonly IResourceItemService _resourceItemService;

        public ResourceItemsController(IResourceItemService resourceItemService)
        {
            _resourceItemService = resourceItemService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateResourceItemDto dto,
            [FromQuery] int organizationId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var result = await _resourceItemService.CreateAsync(
                dto, userId, organizationId);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id, organizationId },
                result);
        }

        [HttpGet]
        public async Task<IActionResult> GetByOrganization(
            [FromQuery] int organizationId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var results = await _resourceItemService.GetByOrganizationAsync(
                userId, organizationId);

            return Ok(results);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(
            int id,
            [FromQuery] int organizationId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId)) 
                return Unauthorized();

            var result = await _resourceItemService.GetByIdAsync(
                id, userId, organizationId);

            if (result == null)
                return NotFound("Resource item not found.");

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateResourceItemDto dto,
            [FromQuery] int organizationId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var result = await _resourceItemService.UpdateAsync(
                id, dto, userId, organizationId);

            if (result == null)
                return NotFound("Resource item not found.");

            return Ok(result);
        }
    }
}