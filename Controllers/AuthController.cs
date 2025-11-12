using Microsoft.AspNetCore.Mvc;
using StaffEdge.BLL.DTO;
using StaffEdge.BLL.Interface;

namespace StaffEdge.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var response = await _authService.Authenticate(loginDto.Email, loginDto.Password);
            if (response == null) return Unauthorized("Invalid credentials");

            return Ok(response);
        }
    }
}
