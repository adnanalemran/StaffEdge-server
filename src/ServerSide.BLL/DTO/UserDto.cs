using System;
using ServerSide.DAL.Domain;

namespace ServerSide.BLL.DTO
{
    public class UserDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string Email { get; set; } = string.Empty;
        public int? GenderId { get; set; }
        public string? GenderName { get; set; }
        public string? Bio { get; set; }
        public string? PhoneNumber { get; set; }
        public string? AlternatePhone { get; set; }
        public string? Address { get; set; }
        public string? Nationality { get; set; }
        public string? NIDOrPassport { get; set; }
        public Role UserRole { get; set; }
        public string UserRoleName => UserRole.ToString();
        public MaritalStatus MaritalStatus { get; set; }
        public string MaritalStatusName => MaritalStatus.ToString();
        public EmploymentType? EmploymentType { get; set; }
        public int? SupervisorId { get; set; }
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }
        public string? EmergencyRelation { get; set; }
        public bool IsActive { get; set; }
        public string? JobTitle { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public string? OfficeLocation { get; set; }
        public DateTime? HireDate { get; set; }
        public DateTime? ProbationEndDate { get; set; }
        public decimal? Salary { get; set; }
        public string? WorkShift { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}



