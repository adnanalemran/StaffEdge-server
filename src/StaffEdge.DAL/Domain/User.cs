using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaffEdge.DAL.Domain
{
    public class User
    {

        public int Id { get; set; }


        public string? Name { get; set; }
        // === Authentication ===
        [Required(ErrorMessage = "Please Enter Email.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please Enter Password.")]
        public string Password { get; set; } = string.Empty;



        public int? GenderId { get; set; }
        public Gender? Gender { get; set; }
        public string? Bio { get; set; }
        public int MyProperty { get; set; }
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
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


    }
}
