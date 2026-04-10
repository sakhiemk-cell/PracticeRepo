using TrackerApi.Dto;
using TrackerApi.Services.Interfaces;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace TrackerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("AllowAll")]
    public class AccountController(ISecurityService _securityService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromForm]UserDto user)
        {
            var token = await _securityService.RegisterUserAsync(user);
            if (string.IsNullOrEmpty(token))
                return BadRequest("Failed to register user");

            return Ok(new { Token = token });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromForm] UserDto user)
        {
            var token = await _securityService.LoginUserAsync(user);
            if (string.IsNullOrEmpty(token))
                return Unauthorized("Invalid credentials");

            return Ok(new { Token = token });
        }
    }
}
