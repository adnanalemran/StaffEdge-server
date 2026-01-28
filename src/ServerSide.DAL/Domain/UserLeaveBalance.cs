using System;
using System.ComponentModel.DataAnnotations;

namespace ServerSide.DAL.Domain
{
    public class UserLeaveBalance
    {
        public int Id { get; set; }
        
        [Required]
        public int UserId { get; set; }
        public User? User { get; set; }
        
        [Required]
        public int LeaveBalanceId { get; set; }
        
        [Required]
        public int TotalDays { get; set; } // Total days allocated for this leave balance
        
        public int UsedDays { get; set; } // Days used (approved leaves)
        
        public int AvailableDays => TotalDays - UsedDays;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
    }
}
