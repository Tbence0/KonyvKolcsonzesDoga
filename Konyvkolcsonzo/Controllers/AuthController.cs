using Konyvkolcsonzo.DTOs;
using Konyvkolcsonzo.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Konyvkolcsonzo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login(LoginDto dto)
        {
            var token = await _userService.LoginAsync(dto);
            if (token == null)
            {
                return Unauthorized("Invalid username or password.");
            }

            return Ok(new LoginResponseDto
            {
                Token = token
            });
        }
    }
}
