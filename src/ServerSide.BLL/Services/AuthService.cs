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
using System.Text;

namespace ServerSide.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(IUserRepository userRepository, IUnitOfWork unitOfWork, AppDbContext context, IConfiguration config)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _context = context;
            _config = config;
        }

        public async Task<AuthResponseDto?> Authenticate(string email, string password)
        {
            var user = await _context.Users
                .Include(u => u.Gender)
                .Include(u => u.Department)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return null;

            // Verify password against hash
            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)) return null;

            // Create JWT
            var tokenHandler = new JwtSecurityTokenHandler();
            var keyString = _config["Jwt:Key"] ?? throw new InvalidOperationException("Missing Jwt:Key configuration.");
            var key = Encoding.ASCII.GetBytes(keyString);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Name ?? ""),
                    
                }),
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
            // Check if user already exists
            var existingUser = await _userRepository.GetByEmailAsync(signupDto.Email);
            if (existingUser != null) return null;

            // Create new user with hashed password
            var user = new User
            {
                Name = signupDto.Name,
                Email = signupDto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(signupDto.Password),
                GenderId = signupDto.GenderId,
                PhoneNumber = signupDto.PhoneNumber,
                UserRole = Role.unknown, // Default role for new signups
                MaritalStatus = MaritalStatus.unknown,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);
            var saved = await _unitOfWork.SaveChangesAsync();
            if (!saved) return null;

            // Reload user with related data (Gender, Department)
            var createdUser = await _context.Users
                .Include(u => u.Gender)
                .Include(u => u.Department)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == signupDto.Email);
            if (createdUser == null) return null;

            // Generate JWT token
            var tokenHandler = new JwtSecurityTokenHandler();
            var keyString = _config["Jwt:Key"] ?? throw new InvalidOperationException("Missing Jwt:Key configuration.");
            var key = Encoding.ASCII.GetBytes(keyString);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, createdUser.Id.ToString()),
                    new Claim(ClaimTypes.Name, createdUser.Name ?? ""),
                }),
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
                // Get user from database (need tracking for update)
                var user = await _context.Users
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
                    return (false, "Failed to update password");
                }

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, $"An error occurred: {ex.Message}");
            }
        }
    }
}

