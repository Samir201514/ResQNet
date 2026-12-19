using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ResQNet.API.Controllers;
using ResQNet.BLL.Services.Interfaces;
using ResQNet.DAL.Models;

namespace ResQNet.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userService.GetUsers();
            return Ok(users);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateUser([FromBody] User user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            user.id = Guid.NewGuid();
            await _userService.CreateUser(user);
            return Ok(new { message = "User created successfully", data = user });
        }
    }
}