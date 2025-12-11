using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerSide.DAL.Domain
{
    public class User
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        // === Authentication ===
        [Required(ErrorMessage = "Please Enter Email.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please Enter Password Hash.")]
        public string PasswordHash { get; set; } = string.Empty;

        // User Profile
        public int? GenderId { get; set; }
        public Gender? Gender { get; set; }
        public string? Bio { get; set; }
        
        // Contact Information
        public string? PhoneNumber { get; set; }
        public string? AlternatePhone { get; set; }
        public string? Address { get; set; }
        public string? Nationality { get; set; }
        public string? NIDOrPassport { get; set; }
        
        // Role & Status
        public Role UserRole { get; set; } = Role.unknown;
        public MaritalStatus MaritalStatus { get; set; } = MaritalStatus.unknown;
        public EmploymentType? EmploymentType { get; set; }
        
        // Organizational Relationships
        public int? SupervisorId { get; set; }
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }
        
        // Emergency Contact
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }
        public string? EmergencyRelation { get; set; }
        
        // Employment Details
        public bool IsActive { get; set; } = true;
        public string? JobTitle { get; set; }
        public string? OfficeLocation { get; set; }
        public DateTime? HireDate { get; set; }
        public DateTime? ProbationEndDate { get; set; }
        public decimal? Salary { get; set; }
        public string? WorkShift { get; set; }
        public string? BloodGroup { get; set; }
        
        // Password Reset
        public string? PasswordResetToken { get; set; }
        public DateTime? PasswordResetTokenExpiry { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

