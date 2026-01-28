using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Microsoft.EntityFrameworkCore;

namespace ServerSide.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly ILeaveBalanceRepository _leaveBalanceRepository;

        public UserService(IUserRepository userRepository, IUnitOfWork unitOfWork, IEmailService emailService, IDepartmentRepository departmentRepository, ILeaveBalanceRepository leaveBalanceRepository)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _departmentRepository = departmentRepository;
            _leaveBalanceRepository = leaveBalanceRepository;
        }

        public async Task<IEnumerable<UserDto>> GetUsersAsync(CancellationToken cancellationToken = default)
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(MapToDto);
        }

        public async Task<PagedResult<UserDto>> GetUsersPagedAsync(int page = 1, int pageSize = 20, CancellationToken cancellationToken = default)
        {
            var (items, total) = await _userRepository.GetPagedAsync(page, pageSize);
            return new PagedResult<UserDto>
            {
                Items = items.Select(MapToDto),
                Total = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<UserDto?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user == null ? null : MapToDto(user);
        }

        public async Task<UserDto?> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            return user == null ? null : MapToDto(user);
        }

        public async Task<bool> CreateUserAsync(CreateUserDto createUserDto, CancellationToken cancellationToken = default)
        {
            var existing = await _userRepository.GetByEmailAsync(createUserDto.Email);
            if (existing != null) return false;

            var user = new User
            {
                Name = createUserDto.Name,
                Email = createUserDto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(createUserDto.Password),
                GenderId = createUserDto.GenderId,
                Bio = createUserDto.Bio,
                PhoneNumber = createUserDto.PhoneNumber,
                AlternatePhone = createUserDto.AlternatePhone,
                Address = createUserDto.Address,
                Nationality = createUserDto.Nationality,
                NIDOrPassport = createUserDto.NIDOrPassport,
                UserRole = createUserDto.UserRole,
                MaritalStatus = createUserDto.MaritalStatus,
                EmploymentType = createUserDto.EmploymentType,
                SupervisorId = createUserDto.SupervisorId,
                EmergencyContactName = createUserDto.EmergencyContactName,
                EmergencyContactPhone = createUserDto.EmergencyContactPhone,
                EmergencyRelation = createUserDto.EmergencyRelation,
                IsActive = createUserDto.IsActive,
                JobTitle = createUserDto.JobTitle,
                DepartmentId = createUserDto.DepartmentId,
                OfficeLocation = createUserDto.OfficeLocation,
                HireDate = createUserDto.HireDate,
                ProbationEndDate = createUserDto.ProbationEndDate,
                Salary = createUserDto.Salary,
                WorkShift = createUserDto.WorkShift,
                BloodGroup = createUserDto.BloodGroup,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> UpdateUserAsync(int id, UpdateUserDto updateUserDto, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id, cancellationToken);
                if (user == null)
                {
                    return false;
                }

                // Update only provided fields
                if (!string.IsNullOrWhiteSpace(updateUserDto.Name)) user.Name = updateUserDto.Name;
                
                // Check if email is being changed and if it already exists
                if (!string.IsNullOrWhiteSpace(updateUserDto.Email) && updateUserDto.Email != user.Email)
                {
                    var existingUser = await _userRepository.GetByEmailAsync(updateUserDto.Email, cancellationToken);
                    if (existingUser != null && existingUser.Id != id)
                    {
                        return false;
                    }
                    user.Email = updateUserDto.Email;
                }
                
                if (updateUserDto.GenderId.HasValue) user.GenderId = updateUserDto.GenderId;
                if (updateUserDto.Bio != null) user.Bio = updateUserDto.Bio;
                if (updateUserDto.PhoneNumber != null) user.PhoneNumber = updateUserDto.PhoneNumber;
                if (updateUserDto.AlternatePhone != null) user.AlternatePhone = updateUserDto.AlternatePhone;
                if (updateUserDto.Address != null) user.Address = updateUserDto.Address;
                if (updateUserDto.Nationality != null) user.Nationality = updateUserDto.Nationality;
                if (updateUserDto.NIDOrPassport != null) user.NIDOrPassport = updateUserDto.NIDOrPassport;
                if (updateUserDto.UserRole.HasValue) user.UserRole = updateUserDto.UserRole.Value;
                if (updateUserDto.MaritalStatus.HasValue) user.MaritalStatus = updateUserDto.MaritalStatus.Value;
                if (updateUserDto.EmploymentType.HasValue) user.EmploymentType = updateUserDto.EmploymentType;
                if (updateUserDto.SupervisorId.HasValue) user.SupervisorId = updateUserDto.SupervisorId;
                if (updateUserDto.EmergencyContactName != null) user.EmergencyContactName = updateUserDto.EmergencyContactName;
                if (updateUserDto.EmergencyContactPhone != null) user.EmergencyContactPhone = updateUserDto.EmergencyContactPhone;
                if (updateUserDto.EmergencyRelation != null) user.EmergencyRelation = updateUserDto.EmergencyRelation;
                if (updateUserDto.IsActive.HasValue) user.IsActive = updateUserDto.IsActive.Value;
                if (updateUserDto.JobTitle != null) user.JobTitle = updateUserDto.JobTitle;
                if (updateUserDto.DepartmentId.HasValue) user.DepartmentId = updateUserDto.DepartmentId;
                if (updateUserDto.OfficeLocation != null) user.OfficeLocation = updateUserDto.OfficeLocation;
                if (updateUserDto.HireDate.HasValue) user.HireDate = updateUserDto.HireDate;
                if (updateUserDto.ProbationEndDate.HasValue) user.ProbationEndDate = updateUserDto.ProbationEndDate;
                if (updateUserDto.Salary.HasValue) user.Salary = updateUserDto.Salary;
                if (updateUserDto.WorkShift != null) user.WorkShift = updateUserDto.WorkShift;
                if (updateUserDto.BloodGroup != null) user.BloodGroup = updateUserDto.BloodGroup;

                await _userRepository.UpdateAsync(user, cancellationToken);
                var saved = await _unitOfWork.SaveChangesAsync(cancellationToken);
                
                return saved;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteUserAsync(int id, CancellationToken cancellationToken = default)
        {
            // Check if user exists
            var user = await _userRepository.GetByIdAsync(id, cancellationToken);
            if (user == null)
            {
                return false;
            }

            // Check if user is a manager of any department
            var departmentsManaged = await _departmentRepository.GetAll(d => d.ManagerId == id);
            if (departmentsManaged != null && departmentsManaged.Any())
            {
                var departmentNames = string.Join(", ", departmentsManaged.Select(d => d.Name));
                var departmentData = departmentsManaged.Select(d => new { Id = d.Id, Name = d.Name }).ToList();
                var exception = new InvalidOperationException($"Cannot delete user. User is currently a manager of the following department(s): {departmentNames}. Please reassign the manager before deleting this user.");
                // Store department data in a way that can be serialized
                foreach (var dept in departmentData)
                {
                    exception.Data[$"Dept_{dept.Id}"] = dept.Name;
                }
                exception.Data["DepartmentCount"] = departmentData.Count;
                exception.Data["DepartmentIds"] = string.Join(",", departmentData.Select(d => d.Id));
                throw exception;
            }

            // Delete all LeaveBalances associated with this user
            var leaveBalances = await _leaveBalanceRepository.GetAll(lb => lb.UserId == id);
            if (leaveBalances != null && leaveBalances.Any())
            {
                foreach (var leaveBalance in leaveBalances)
                {
                    await _leaveBalanceRepository.Remove(leaveBalance);
                }
            }

            await _userRepository.DeleteAsync(id, cancellationToken);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<(bool Success, string? GeneratedPassword, string? ErrorMessage)> InviteUserAsync(InviteUserDto inviteUserDto, CancellationToken cancellationToken = default)
        {
            try
            {
                // Check if user already exists
                var existingUser = await _userRepository.GetByEmailAsync(inviteUserDto.Email);
                if (existingUser != null)
                {
                    return (false, null, "User with this email already exists");
                }

                // Validate role ID
                if (!Enum.IsDefined(typeof(Role), inviteUserDto.RoleId))
                {
                    return (false, null, "Invalid role ID. Valid values: 1=Admin, 2=Employee, 3=unknown, 4=UnAuthorized");
                }

                var role = (Role)inviteUserDto.RoleId;

                // Generate secure password
                var generatedPassword = GenerateSecurePassword();

                // Create new user
                var user = new User
                {
                    Name = inviteUserDto.Name,
                    Email = inviteUserDto.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(generatedPassword),
                    UserRole = role,
                    IsActive = true,
                    MaritalStatus = MaritalStatus.unknown,
                    CreatedAt = DateTime.UtcNow
                };

                await _userRepository.AddAsync(user);
                var saved = await _unitOfWork.SaveChangesAsync(cancellationToken);

                if (!saved)
                {
                    return (false, null, "Failed to create user");
                }

                // Send invitation email
                var emailBody = BuildInvitationEmailBody(inviteUserDto.Email, generatedPassword, role, inviteUserDto.Message);
                var emailSent = await _emailService.SendEmailAsync(
                    inviteUserDto.Email,
                    "Welcome to ServerSide - Your Account Credentials",
                    emailBody,
                    isHtml: true,
                    cancellationToken);

                if (!emailSent)
                {
                    return (true, generatedPassword, "User created successfully, but email sending failed. Please provide credentials manually.");
                }

                return (true, generatedPassword, null);
            }
            catch (Exception ex)
            {
                return (false, null, $"An error occurred: {ex.Message}");
            }
        }

        private static string GenerateSecurePassword(int length = 12)
        {
            const string uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lowercase = "abcdefghijklmnopqrstuvwxyz";
            const string digits = "0123456789";
            const string special = "!@#$%^&*";
            const string allChars = uppercase + lowercase + digits + special;

            using var rng = RandomNumberGenerator.Create();
            var password = new StringBuilder();
            var buffer = new byte[4];

            // Ensure at least one character from each category
            password.Append(uppercase[GetRandomInt(rng, uppercase.Length)]);
            password.Append(lowercase[GetRandomInt(rng, lowercase.Length)]);
            password.Append(digits[GetRandomInt(rng, digits.Length)]);
            password.Append(special[GetRandomInt(rng, special.Length)]);

            // Fill the rest randomly
            for (int i = password.Length; i < length; i++)
            {
                password.Append(allChars[GetRandomInt(rng, allChars.Length)]);
            }

            // Shuffle the password
            var passwordArray = password.ToString().ToCharArray();
            for (int i = passwordArray.Length - 1; i > 0; i--)
            {
                int j = GetRandomInt(rng, i + 1);
                (passwordArray[i], passwordArray[j]) = (passwordArray[j], passwordArray[i]);
            }

            return new string(passwordArray);
        }

        private static int GetRandomInt(RandomNumberGenerator rng, int max)
        {
            var buffer = new byte[4];
            rng.GetBytes(buffer);
            var value = BitConverter.ToUInt32(buffer, 0);
            return (int)(value % (uint)max);
        }

        private static string BuildInvitationEmailBody(string email, string password, Role role, string? customMessage)
        {
            var roleName = role.ToString();
            var message = !string.IsNullOrWhiteSpace(customMessage) 
                ? $"<p><strong>Message:</strong> {customMessage}</p>" 
                : "";

            return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #4CAF50; color: white; padding: 20px; text-align: center; border-radius: 5px 5px 0 0; }}
        .content {{ background-color: #f9f9f9; padding: 20px; border: 1px solid #ddd; }}
        .credentials {{ background-color: #fff; padding: 15px; margin: 15px 0; border-left: 4px solid #4CAF50; }}
        .credentials strong {{ color: #4CAF50; }}
        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
        .warning {{ background-color: #fff3cd; border: 1px solid #ffc107; padding: 10px; margin: 15px 0; border-radius: 4px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>Welcome to ServerSide!</h1>
        </div>
        <div class=""content"">
            <p>Hello,</p>
            <p>You have been invited to join our team. Your account has been created with the following credentials:</p>
            
            <div class=""credentials"">
                <p><strong>Email:</strong> {email}</p>
                <p><strong>Password:</strong> {password}</p>
                <p><strong>Role:</strong> {roleName}</p>
            </div>

            {message}

            <div class=""warning"">
                <p><strong>⚠️ Important:</strong> Please change your password after your first login for security purposes.</p>
            </div>

            <p>You can now log in to the system using the credentials above.</p>
            <p>If you have any questions or need assistance, please contact your administrator.</p>
        </div>
        <div class=""footer"">
            <p>This is an automated message. Please do not reply to this email.</p>
            <p>&copy; {DateTime.UtcNow.Year} ServerSide. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
        }

        private static UserDto MapToDto(User user)
        {
            return new UserDto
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
        }
    }
}

