using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ResQNet.API.Controllers;
using ResQNet.BLL.DTOs.User;
using ResQNet.BLL.Interfaces;
using ResQNet.DAL.Models;
using System.Security.Claims;

namespace ResQNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public UsersController(IUserService userService, IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var profile = await _userService.GetProfileAsync(userId);

            return Ok(new
            {
                success = true,
                message = "Profile retrieved successfully.",
                data = _mapper.Map<UserDto>(profile)
            });
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateMyProfile(UpdateUserDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var profile = await _userService.UpdateProfileAsync(
                userId,
                dto.DisplayName,
       dto.PhoneNumber);

            return Ok(new
            {
                success = true,
                message = "Profile updated successfully.",
                data = _mapper.Map<UserDto>(profile)
            });
        }
    }
}