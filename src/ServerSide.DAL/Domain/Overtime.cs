using System;
using System.ComponentModel.DataAnnotations;

namespace ServerSide.DAL.Domain
{
    /// <summary>
    /// Represents employee overtime hours
    /// </summary>
    public class Overtime
    {
        public int Id { get; set; }
        
        [Required]
        public int EmployeeId { get; set; }
        public User? Employee { get; set; }
        
        [Required]
        public DateTime Date { get; set; }
        
        [Required]
        public TimeSpan Hours { get; set; } // Overtime hours
        
        [MaxLength(500)]
        public string? Reason { get; set; }
        
        public OvertimeType Type { get; set; } = OvertimeType.Regular;
        
        public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;
        
        public int? ApprovedById { get; set; }
        public User? ApprovedBy { get; set; }
        
        public DateTime? ApprovedAt { get; set; }
        
        [MaxLength(500)]
        public string? ApprovalNotes { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
    
    public enum OvertimeType
    {
        Regular = 1, // Regular overtime
        Holiday = 2, // Overtime on holiday
        Weekend = 3 // Overtime on weekend
    }
    
    public enum ApprovalStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3
    }
}
