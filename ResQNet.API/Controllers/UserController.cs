using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ResQNet.API.Controllers;
using ResQNet.BLL.Services.Interfaces;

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
    } 
}