using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResQNet.BLL.DTOs.Authentication;
using ResQNet.BLL.Interfaces;

namespace ResQNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;

        public AuthController(
            IAuthService authService,
            IUserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var result = await _authService.RegisterAsync(
                dto.DisplayName,
                dto.Email,
                dto.Password,
                dto.PhoneNumber);

            var response = new AuthResponseDto
            {
                UserId = result.User.Id,
                DisplayName = dto.DisplayName,
                Email = result.User.Email!,
                AccessToken = result.Token,
                ExpiresAtUtc = result.ExpiresAtUtc
            };

            return Created("api/auth/register", new
                {
                    success = true,
                    message = "Registration successful.",
                    data = response
                });
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _authService.LoginAsync(
                dto.Email,
                dto.Password);

            var profile = await _userService.GetProfileAsync(result.User.Id);

            var response = new AuthResponseDto
            {
                UserId = result.User.Id,
                DisplayName = profile.DisplayName,
                Email = result.User.Email!,
                AccessToken = result.Token,
                ExpiresAtUtc = result.ExpiresAtUtc
            };

            return Ok(new
            {
                success = true,
                message = "Login successful.",
                data = response
            });
        }
    }
}