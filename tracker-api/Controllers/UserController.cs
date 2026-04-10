using TrackerApi.Dto;
using TrackerApi.Services.Interfaces;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrackerApi.Services.Interfaces;
using System.Security.Claims;
using OpenIddict.Abstractions;
using TrackerApi.Data;

namespace TrackerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("AllowAll")]
    public class UserController(ISecurityService _securityService, IUserService _userService) : ControllerBase
    {
        
        [HttpPost("signup")]
        public async Task<IActionResult> Register([FromBody] UserDto user)
        {
            if(user == null)
                return BadRequest("User details not supplied");

            var token = await _securityService.RegisterUserAsync(user);
            if (string.IsNullOrEmpty(token))
                return BadRequest("Failed to register user");

            return Ok(new { Token = token });
        }
        
        [HttpPost("signin")]
        public async Task<IActionResult> Login([FromBody] UserDto user)
        {
            if (user == null)
                return BadRequest("User details not supplied");

            var token = await _securityService.LoginUserAsync(user);
            if (string.IsNullOrEmpty(token))
                return Unauthorized("Invalid credentials");

            return Ok(new { Token = token });
        }

        [HttpGet("test")]
        public async Task<IActionResult> Test()
        {
            return Ok("from the api");
        }

        [HttpGet("all")]
        public async Task<IActionResult> All()
        {
            var users = await _userService.GetAllUsersAsync();
            if (users == null)
            {
                return BadRequest("Failed to retrieve users");
            }

            return Ok(users);
        }
    }
}
