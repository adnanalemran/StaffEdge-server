using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System;
using System.Threading;

namespace ServerSide.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUserRepository userRepository, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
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
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return false;

            if (!string.IsNullOrEmpty(updateUserDto.Name)) user.Name = updateUserDto.Name;
            if (!string.IsNullOrEmpty(updateUserDto.Email)) user.Email = updateUserDto.Email;
            if (!string.IsNullOrEmpty(updateUserDto.Password)) user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(updateUserDto.Password);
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

            await _userRepository.UpdateAsync(user);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> DeleteUserAsync(int id, CancellationToken cancellationToken = default)
        {
            await _userRepository.DeleteAsync(id);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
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

