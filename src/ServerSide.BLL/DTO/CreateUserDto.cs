using ServerSide.DAL.Domain;
using System.ComponentModel.DataAnnotations;

namespace ServerSide.BLL.DTO
{
    public class CreateUserDto
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        [MinLength(2, ErrorMessage = "Name must be at least 2 characters")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [MaxLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        [MaxLength(100, ErrorMessage = "Password cannot exceed 100 characters")]
        public string Password { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Invalid Gender ID")]
        public int? GenderId { get; set; }

        [MaxLength(500, ErrorMessage = "Bio cannot exceed 500 characters")]
        public string? Bio { get; set; }

        [Phone(ErrorMessage = "Invalid phone number format")]
        [MaxLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
        public string? PhoneNumber { get; set; }

        [Phone(ErrorMessage = "Invalid alternate phone format")]
        [MaxLength(20, ErrorMessage = "Alternate phone cannot exceed 20 characters")]
        public string? AlternatePhone { get; set; }

        [MaxLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        public string? Address { get; set; }

        [MaxLength(50, ErrorMessage = "Nationality cannot exceed 50 characters")]
        public string? Nationality { get; set; }

        [MaxLength(50, ErrorMessage = "NID/Passport cannot exceed 50 characters")]
        public string? NIDOrPassport { get; set; }

        public Role UserRole { get; set; } = Role.unknown;
        public MaritalStatus MaritalStatus { get; set; } = MaritalStatus.unknown;
        public EmploymentType? EmploymentType { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Invalid Supervisor ID")]
        public int? SupervisorId { get; set; }

        [MaxLength(100, ErrorMessage = "Emergency contact name cannot exceed 100 characters")]
        public string? EmergencyContactName { get; set; }

        [Phone(ErrorMessage = "Invalid emergency contact phone format")]
        [MaxLength(20, ErrorMessage = "Emergency phone cannot exceed 20 characters")]
        public string? EmergencyContactPhone { get; set; }

        [MaxLength(50, ErrorMessage = "Emergency relation cannot exceed 50 characters")]
        public string? EmergencyRelation { get; set; }

        public bool IsActive { get; set; } = true;

        [MaxLength(100, ErrorMessage = "Job title cannot exceed 100 characters")]
        public string? JobTitle { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Invalid Department ID")]
        public int? DepartmentId { get; set; }

        [MaxLength(100, ErrorMessage = "Office location cannot exceed 100 characters")]
        public string? OfficeLocation { get; set; }

        public DateTime? HireDate { get; set; }
        public DateTime? ProbationEndDate { get; set; }

        [Range(0, 999999999.99, ErrorMessage = "Salary must be between 0 and 999,999,999.99")]
        public decimal? Salary { get; set; }

        [MaxLength(50, ErrorMessage = "Work shift cannot exceed 50 characters")]
        public string? WorkShift { get; set; }

        [MaxLength(10, ErrorMessage = "Blood group cannot exceed 10 characters")]
        [RegularExpression(@"^(A|B|AB|O)[+-]$", ErrorMessage = "Invalid blood group format (e.g., A+, B-, AB+, O-)")]
        public string? BloodGroup { get; set; }
    }
}


