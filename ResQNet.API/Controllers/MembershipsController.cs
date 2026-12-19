using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ResQNet.BLL.DTOs.Membership;
using ResQNet.BLL.Interfaces;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace ResQNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MembershipsController : ControllerBase
    {
        private readonly IMembershipService _membershipService;
        private readonly IMapper _mapper;

        public MembershipsController(IMembershipService membershipService, IMapper mapper)
        {
            _membershipService = membershipService;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<IActionResult> AddMember([FromQuery] int organizationId, CreateMembershipDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var membership = await _membershipService.AddAsync(
                organizationId,
                userId,
                dto.Email,
                dto.Role);

            return StatusCode(201, new
            {
                success = true,
                message = "Member added successfully.",
                data = _mapper.Map<MembershipDto>(membership)
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetMembers([FromQuery] int organizationId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var members = await _membershipService.GetMembersAsync(organizationId, userId);

            return Ok(new
            {
                success = true,
                message = "Members retrieved successfully.",
                data = _mapper.Map<List<MembershipDto>>(members)
            });
        }

        [HttpPut("{membershipId:int}/role")]
        public async Task<IActionResult> UpdateRole(
            [FromQuery] int organizationId,
            int membershipId,
            UpdateMembershipRoleDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var membership = await _membershipService.UpdateRoleAsync(
                organizationId,
                membershipId,
                userId,
                dto.Role);

            return Ok(new
            {
                success = true,
                message = "Member role updated successfully.",
                data = _mapper.Map<MembershipDto>(membership)
            });
        }

        [HttpDelete("{membershipId:int}")]
        public async Task<IActionResult> RemoveMember([FromQuery] int organizationId, int membershipId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            await _membershipService.RemoveAsync(
                organizationId,
                membershipId,
                userId);

            return Ok(new
            {
                success = true,
                message = "Membership deactivated successfully."
            });
        }
    }
}