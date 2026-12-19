using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResQNet.BLL.DTOs.Organization;
using ResQNet.BLL.Interfaces;
using System.Security.Claims;

namespace ResQNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrganizationsController : ControllerBase
    {
        private readonly IOrganizationService _organizationService;
        private readonly IMapper _mapper;

        public OrganizationsController(
            IOrganizationService organizationService,
            IMapper mapper)
        {
            _organizationService = organizationService;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrganizationDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var organization = await _organizationService.CreateAsync(
                userId,
                dto.Name,
                dto.Description,
                dto.Country);

            return StatusCode(201, new
            {
                success = true,
                message = "Organization created successfully.",
                data = _mapper.Map<OrganizationDto>(organization)
            });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var organization = await _organizationService.GetByIdAsync(
                id,
                userId);

            return Ok(new
            {
                success = true,
                message = "Organization retrieved successfully.",
                data = _mapper.Map<OrganizationDto>(organization)
            });
        }

        [HttpGet("my-organizations")]
        public async Task<IActionResult> GetMyOrganizations()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var organizations =
                await _organizationService.GetMyOrganizationsAsync(userId);

            return Ok(new
            {
                success = true,
                message = "Organizations retrieved successfully.",
                data = _mapper.Map<List<OrganizationDto>>(organizations)
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            UpdateOrganizationDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var organization = await _organizationService.UpdateAsync(
                id,
                userId,
                dto.Name,
                dto.Description,
                dto.Country);

            return Ok(new
            {
                success = true,
                message = "Organization updated successfully.",
                data = _mapper.Map<OrganizationDto>(organization)
            });
        }
    }
}