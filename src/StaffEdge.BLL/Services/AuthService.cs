using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StaffEdge.BLL.DTO;
using StaffEdge.BLL.Interface;
using StaffEdge.DAL.Interface;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StaffEdge.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _config;

        public AuthService(IUserRepository userRepository, IConfiguration config)
        {
            _userRepository = userRepository;
            _config = config;
        }

        public async Task<AuthResponseDto?> Authenticate(string email, string password)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null) return null;

            // Verify password
            if (!BCrypt.Net.BCrypt.Verify(password, user.Password)) return null;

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
                Department = user.Department,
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
    }
}
