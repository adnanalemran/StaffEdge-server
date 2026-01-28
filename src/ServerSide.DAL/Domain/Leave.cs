using System;
using System.ComponentModel.DataAnnotations;

namespace ServerSide.DAL.Domain
{
    public class Leave
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }
        public User? Employee { get; set; }

        public int LeaveBalanceId { get; set; }
        public LeaveBalance? LeaveBalance { get; set; }
        
        [Required]
        public DateTime StartDate { get; set; }
        
        [Required]
        public DateTime EndDate { get; set; }
        
        public int NumberOfDays { get; set; }
        
        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
        
        public string? RejectionReason { get; set; }
        
        public int? ApprovedBy { get; set; }
        public User? Approver { get; set; }
        
        public DateTime? ApprovedAt { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
