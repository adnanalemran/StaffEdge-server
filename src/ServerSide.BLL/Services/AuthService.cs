using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Data;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ServerSide.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;
        private readonly IEmailService _emailService;

        public AuthService(IUserRepository userRepository, IUnitOfWork unitOfWork, AppDbContext context, IConfiguration config, IEmailService emailService)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _context = context;
            _config = config;
            _emailService = emailService;
        }

        public async Task<AuthResponseDto?> Authenticate(string email, string password)
        {
            var user = await _context.Users
                .Include(u => u.Gender)
                .Include(u => u.Department)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return null;

            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)) return null;

            var tokenHandler = new JwtSecurityTokenHandler();
            var keyString = _config["Jwt:Key"] ?? throw new InvalidOperationException("Missing Jwt:Key configuration.");
            var key = Encoding.UTF8.GetBytes(keyString);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Name ?? ""),
                    new Claim(ClaimTypes.Role, ((int)user.UserRole).ToString()),
                }),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            var userDto = new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                GenderId = user.GenderId,
                GenderName = user.Gender?.Name,
                Bio = user.Bio,
                PhoneNumber = user.PhoneNumber,
                AlternatePhone = user.AlternatePhone,
                Address = user.Address,
                Nationality = user.Nationality,
                NIDOrPassport = user.NIDOrPassport,
                UserRole = user.UserRole,
                MaritalStatus = user.MaritalStatus,
                EmploymentType = user.EmploymentType,
                SupervisorId = user.SupervisorId,
                EmergencyContactName = user.EmergencyContactName,
                EmergencyContactPhone = user.EmergencyContactPhone,
                EmergencyRelation = user.EmergencyRelation,
                IsActive = user.IsActive,
                JobTitle = user.JobTitle,
                DepartmentId = user.DepartmentId,
                DepartmentName = user.Department?.Name,
                OfficeLocation = user.OfficeLocation,
                HireDate = user.HireDate,
                ProbationEndDate = user.ProbationEndDate,
                Salary = user.Salary,
                WorkShift = user.WorkShift,
                CreatedAt = user.CreatedAt
            };

            return new AuthResponseDto
            {
                Token = tokenHandler.WriteToken(token),
                User = userDto
            };
        }

        public async Task<AuthResponseDto?> Register(SignupDto signupDto)
        {
            var existingUser = await _userRepository.GetByEmailAsync(signupDto.Email);
            if (existingUser != null) return null;

            var user = new User
            {
                Name = signupDto.Name,
                Email = signupDto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(signupDto.Password),
                GenderId = signupDto.GenderId,
                PhoneNumber = signupDto.PhoneNumber,
                UserRole = Role.unknown,
                MaritalStatus = MaritalStatus.unknown,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);
            var saved = await _unitOfWork.SaveChangesAsync();
            if (!saved) return null;

            var createdUser = await _context.Users
                .Include(u => u.Gender)
                .Include(u => u.Department)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == signupDto.Email);
            if (createdUser == null) return null;

            var tokenHandler = new JwtSecurityTokenHandler();
            var keyString = _config["Jwt:Key"] ?? throw new InvalidOperationException("Missing Jwt:Key configuration.");
            var key = Encoding.UTF8.GetBytes(keyString);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, createdUser.Id.ToString()),
                    new Claim(ClaimTypes.Name, createdUser.Name ?? ""),
                    new Claim(ClaimTypes.Role, ((int)createdUser.UserRole).ToString()),
                }),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            var userDto = new UserDto
            {
                Id = createdUser.Id,
                Name = createdUser.Name,
                Email = createdUser.Email,
                GenderId = createdUser.GenderId,
                GenderName = createdUser.Gender?.Name,
                Bio = createdUser.Bio,
                PhoneNumber = createdUser.PhoneNumber,
                AlternatePhone = createdUser.AlternatePhone,
                Address = createdUser.Address,
                Nationality = createdUser.Nationality,
                NIDOrPassport = createdUser.NIDOrPassport,
                UserRole = createdUser.UserRole,
                MaritalStatus = createdUser.MaritalStatus,
                EmploymentType = createdUser.EmploymentType,
                SupervisorId = createdUser.SupervisorId,
                EmergencyContactName = createdUser.EmergencyContactName,
                EmergencyContactPhone = createdUser.EmergencyContactPhone,
                EmergencyRelation = createdUser.EmergencyRelation,
                IsActive = createdUser.IsActive,
                JobTitle = createdUser.JobTitle,
                DepartmentId = createdUser.DepartmentId,
                DepartmentName = createdUser.Department?.Name,
                OfficeLocation = createdUser.OfficeLocation,
                HireDate = createdUser.HireDate,
                ProbationEndDate = createdUser.ProbationEndDate,
                Salary = createdUser.Salary,
                WorkShift = createdUser.WorkShift,
                CreatedAt = createdUser.CreatedAt
            };

            return new AuthResponseDto
            {
                Token = tokenHandler.WriteToken(token),
                User = userDto
            };
        }

        public async Task<(bool Success, string? ErrorMessage)> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto)
        {
            try
            {
                // Get user from database with tracking enabled so password updates are persisted
                var user = await _context.Users
                    .AsTracking()
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user == null)
                {
                    return (false, "User not found");
                }

                // Verify current password
                if (!BCrypt.Net.BCrypt.Verify(changePasswordDto.CurrentPassword, user.PasswordHash))
                {
                    return (false, "Current password is incorrect");
                }

                // Check if new password is different from current password
                if (BCrypt.Net.BCrypt.Verify(changePasswordDto.NewPassword, user.PasswordHash))
                {
                    return (false, "New password must be different from current password");
                }

                // Update password with new hash
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.NewPassword);

                // Save changes
                var saved = await _unitOfWork.SaveChangesAsync();
                if (!saved)
                {
                    // This should be rare now that tracking is enabled; return a clearer message
                    return (false, "Failed to update password. No changes were saved to the database.");
                }

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, $"An error occurred: {ex.Message}");
            }
        }

        public async Task<(bool Success, string? ErrorMessage)> ForgetPasswordAsync(ForgetPasswordDto forgetPasswordDto)
        {
            try
            {
                var email = forgetPasswordDto.Email?.Trim();
                if (string.IsNullOrWhiteSpace(email))
                    return (false, "Email is required");

                // Normalize email to lowercase for case-insensitive comparison
                var normalizedEmail = email.ToLowerInvariant();

                var user = await _context.Users
                    .AsTracking()
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);

                if (user == null)
                    return (true, null); // Return success to prevent email enumeration

                // Generate and save reset token
                user.PasswordResetToken = GenerateResetToken();
                user.PasswordResetTokenExpiry = DateTime.UtcNow.AddHours(1);

                if (!await _unitOfWork.SaveChangesAsync())
                    return (false, "Failed to save reset token");

                // Send reset email
                var emailBody = BuildPasswordResetEmailBody(user.Email, user.PasswordResetToken);
                if (!await _emailService.SendEmailAsync(user.Email, "Password Reset Request - ServerSide", emailBody, isHtml: true))
                    return (false, "Failed to send reset email");

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, $"An error occurred: {ex.Message}");
            }
        }

        public async Task<(bool Success, string? ErrorMessage)> ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
        {
            try
            {
                var email = resetPasswordDto.Email?.Trim();
                var resetToken = resetPasswordDto.ResetToken?.Trim();

                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(resetToken))
                    return (false, "Email and reset token are required");

                // Normalize email to lowercase for case-insensitive comparison
                var normalizedEmail = email.ToLowerInvariant();

                var user = await _context.Users
                    .AsTracking()
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);

                if (user == null)
                    return (false, "Invalid email address");

                if (string.IsNullOrWhiteSpace(user.PasswordResetToken))
                    return (false, "No password reset request found. Please request a new password reset.");

                if (user.PasswordResetToken.Trim() != resetToken)
                    return (false, "Invalid reset token. Please check the token from your email.");

                if (user.PasswordResetTokenExpiry == null || user.PasswordResetTokenExpiry < DateTime.UtcNow)
                {
                    user.PasswordResetToken = null;
                    user.PasswordResetTokenExpiry = null;
                    await _unitOfWork.SaveChangesAsync();
                    return (false, "Reset token has expired. Please request a new password reset.");
                }

                // Update password and clear token
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(resetPasswordDto.NewPassword);
                user.PasswordResetToken = null;
                user.PasswordResetTokenExpiry = null;

                if (!await _unitOfWork.SaveChangesAsync())
                    return (false, "Failed to reset password");

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, $"An error occurred: {ex.Message}");
            }
        }

        private static string GenerateResetToken()
        {
            // Generate a secure random token
            using var rng = RandomNumberGenerator.Create();
            var bytes = new byte[32];
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .Replace("=", "")
                .Substring(0, 32); // 32 character token
        }

        private static string BuildPasswordResetEmailBody(string email, string resetToken)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #4CAF50; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background-color: #f9f9f9; padding: 20px; border: 1px solid #ddd; }}
        .token-box {{ background-color: #fff; padding: 15px; margin: 15px 0; border-left: 4px solid #4CAF50; font-family: monospace; font-size: 16px; word-break: break-all; }}
        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
        .warning {{ background-color: #fff3cd; border: 1px solid #ffc107; padding: 10px; margin: 15px 0; border-radius: 4px; }}
        .button {{ display: inline-block; padding: 12px 24px; background-color: #4CAF50; color: white; text-decoration: none; border-radius: 4px; margin: 10px 0; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>Password Reset Request</h1>
        </div>
        <div class=""content"">
            <p>Hello,</p>
            <p>We received a request to reset your password for your ServerSide account.</p>
            
            <p><strong>Your Reset Token:</strong></p>
            <div class=""token-box"">
                <code style=""font-size: 18px; letter-spacing: 2px; user-select: all;"">{resetToken}</code>
            </div>
            <p><small>Click to select all, or copy the token exactly as shown above (32 characters, no spaces)</small></p>

            <p>Use this token to reset your password. The token will expire in <strong>1 hour</strong>.</p>

            <div class=""warning"">
                <p><strong>⚠️ Security Notice:</strong></p>
                <ul>
                    <li>If you did not request this password reset, please ignore this email.</li>
                    <li>Do not share this token with anyone.</li>
                    <li>The token will expire in 1 hour for security reasons.</li>
                </ul>
            </div>

            <p>To reset your password, use the following endpoint:</p>
            <p><strong>POST /api/auth/reset-password</strong></p>
            <p>With the following data:</p>
            <ul>
                <li>Email: {email}</li>
                <li>ResetToken: {resetToken}</li>
                <li>NewPassword: (your new password)</li>
            </ul>

            <p>If you have any questions or need assistance, please contact support.</p>
        </div>
        <div class=""footer"">
            <p>This is an automated message. Please do not reply to this email.</p>
            <p>&copy; {DateTime.UtcNow.Year} ServerSide. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }
    }
}

