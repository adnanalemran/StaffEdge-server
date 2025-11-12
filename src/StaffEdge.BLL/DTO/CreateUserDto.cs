using StaffEdge.DAL.Domain;
using System.ComponentModel.DataAnnotations;

namespace StaffEdge.BLL.DTO
{
    public class CreateUserDto
    {
        [Required(ErrorMessage = "Please Enter Name.")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Please Enter Email.")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please Enter Password.")]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        public int? GenderId { get; set; }
        public string? Bio { get; set; }
        public string? PhoneNumber { get; set; }
        public string? AlternatePhone { get; set; }
        public string? Address { get; set; }
        public string? Nationality { get; set; }
        public string? NIDOrPassport { get; set; }
        public Role UserRole { get; set; } = Role.unknown;
        public MaritalStatus MaritalStatus { get; set; } = MaritalStatus.unknown;
        public EmploymentType? EmploymentType { get; set; }
        public int? SupervisorId { get; set; }
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }
        public string? EmergencyRelation { get; set; }
        public bool IsActive { get; set; } = true;
        public string? JobTitle { get; set; }
        public string? Department { get; set; }
        public string? OfficeLocation { get; set; }
        public DateTime? HireDate { get; set; }
        public DateTime? ProbationEndDate { get; set; }
        public decimal? Salary { get; set; }
        public string? WorkShift { get; set; }
        public string? BloodGroup { get; set; }
    }
}

