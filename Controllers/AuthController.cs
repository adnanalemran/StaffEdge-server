using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using System.Security.Claims;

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

        /// <summary>
        /// Change password for the authenticated user
        /// </summary>
        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Get user ID from JWT token claims
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            var (success, errorMessage) = await _authService.ChangePasswordAsync(userId, changePasswordDto);

            if (!success)
            {
                return BadRequest(new { message = errorMessage ?? "Failed to change password" });
            }

            return Ok(new { message = "Password changed successfully" });
        }

        /// <summary>
        /// Request password reset - sends reset token to email
        /// </summary>
        [HttpPost("forget-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordDto forgetPasswordDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var (success, errorMessage) = await _authService.ForgetPasswordAsync(forgetPasswordDto);

            if (!success)
            {
                return BadRequest(new { message = errorMessage ?? "Failed to process password reset request" });
            }

            // Always return success to prevent email enumeration
            return Ok(new { message = "If the email exists, a password reset token has been sent." });
        }

        /// <summary>
        /// Reset password using reset token
        /// </summary>
        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto resetPasswordDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var (success, errorMessage) = await _authService.ResetPasswordAsync(resetPasswordDto);

            if (!success)
            {
                return BadRequest(new { message = errorMessage ?? "Failed to reset password" });
            }

            return Ok(new { message = "Password reset successfully. You can now login with your new password." });
        }
    }
}

