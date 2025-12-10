using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;

namespace ServerSide.Controllers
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

        [HttpPost("signup")]
        public async Task<IActionResult> Signup(SignupDto signupDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _authService.Register(signupDto);
            if (response == null) return BadRequest("Email already exists or registration failed");

            return Ok(response);
        }
    }
}

