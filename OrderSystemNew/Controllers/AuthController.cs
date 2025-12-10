using Microsoft.AspNetCore.Mvc;
using OrderSystem.Api.DTOs;
using OrderSystem.Api.Services;

namespace OrderSystem.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly JwtService _jwtService;

        public AuthController(JwtService jwtService)
        {
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            // Replace with proper DB validation later
            if (dto.Username == "admin" && dto.Password == "admin123")
            {
                var token = _jwtService.GenerateToken(dto.Username);
                return Ok(new { Token = token });
            }

            return Unauthorized("Invalid username or password");
        }
    }
}
