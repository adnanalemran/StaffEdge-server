using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;

namespace ServerSide.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmailController : ControllerBase
    {
        private readonly IEmailService _emailService;
        private readonly ILogger<EmailController> _logger;

        public EmailController(IEmailService emailService, ILogger<EmailController> logger)
        {
            _emailService = emailService;
            _logger = logger;
        }

        /// <summary>
        /// Send a simple email
        /// </summary>
        [HttpPost("send")]
        [AllowAnonymous]
        public async Task<IActionResult> SendEmail([FromBody] EmailDto emailDto, CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(emailDto.To) || string.IsNullOrWhiteSpace(emailDto.Subject))
                {
                    return BadRequest(new { message = "To and Subject are required" });
                }

                var result = await _emailService.SendEmailAsync(emailDto, cancellationToken);

                if (result)
                {
                    return Ok(new { message = "Email sent successfully" });
                }

                return StatusCode(500, new { message = "Failed to send email" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email");
                return StatusCode(500, new { message = "An error occurred while sending email", error = ex.Message });
            }
        }

        /// <summary>
        /// Test email service configuration
        /// </summary>
        [HttpPost("test")]
        [AllowAnonymous]
        public async Task<IActionResult> TestEmail([FromQuery] string? testEmail, CancellationToken cancellationToken = default)
        {
            try
            {
                var email = testEmail ?? "test@example.com";
                var emailDto = new EmailDto
                {
                    To = email,
                    Subject = "Test Email from ServerSide",
                    Body = @"
                        <html>
                        <body>
                            <h2>Email Service Test</h2>
                            <p>This is a test email from your ServerSide application.</p>
                            <p>If you received this email, your email service is configured correctly!</p>
                            <p><strong>Timestamp:</strong> " + DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC") + @"</p>
                        </body>
                        </html>",
                    IsHtml = true
                };

                var result = await _emailService.SendEmailAsync(emailDto, cancellationToken);

                if (result)
                {
                    return Ok(new { message = $"Test email sent successfully to {email}" });
                }

                return StatusCode(500, new { message = "Failed to send test email. Please check your email configuration." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending test email");
                return StatusCode(500, new { message = "An error occurred while sending test email", error = ex.Message });
            }
        }
    }
}

