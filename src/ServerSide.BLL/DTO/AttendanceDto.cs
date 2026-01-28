using System;

namespace ServerSide.BLL.DTO
{
    public class AttendanceDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime ClockInTime { get; set; }
        public DateTime? ClockOutTime { get; set; }
        public TimeSpan? BreakDuration { get; set; }
        public TimeSpan? TotalWorkHours { get; set; }
        public string? WorkLocation { get; set; }
        public string? Notes { get; set; }
        public int Status { get; set; }
        public string? StatusName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class ClockInDto
    {
        public string? WorkLocation { get; set; } = "office";
        public string? Notes { get; set; }
        public DateTime? ClientClockInTime { get; set; }
    }

    public class ClockOutDto
    {
        public TimeSpan? BreakDuration { get; set; }
        public string? Notes { get; set; }
    }
}
