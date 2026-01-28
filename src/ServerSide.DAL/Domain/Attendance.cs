using System;
using System.ComponentModel.DataAnnotations;

namespace ServerSide.DAL.Domain
{
    /// <summary>
    /// Represents an employee attendance record (clock in/out)
    /// </summary>
    public class Attendance
    {
        public int Id { get; set; }
        
        [Required]
        public int EmployeeId { get; set; }
        public User? Employee { get; set; }
        
        [Required]
        public DateTime ClockInTime { get; set; }
        
        public DateTime? ClockOutTime { get; set; }
        
        public TimeSpan? BreakDuration { get; set; } // Total break time in minutes
        
        public TimeSpan? TotalWorkHours { get; set; } // Calculated work hours
        
        public string? WorkLocation { get; set; } // office, remote, on-site, etc.
        
        public string? Notes { get; set; }
        
        public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
    
    public enum AttendanceStatus
    {
        Present = 1,
        Absent = 2,
        Late = 3,
        EarlyLeave = 4,
        HalfDay = 5
    }
}
