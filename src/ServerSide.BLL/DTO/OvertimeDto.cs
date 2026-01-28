using System;

namespace ServerSide.BLL.DTO
{
    public class OvertimeDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Hours { get; set; }
        public string? Reason { get; set; }
        public int Type { get; set; }
        public string? TypeName { get; set; }
        public int Status { get; set; }
        public string? StatusName { get; set; }
        public int? ApprovedById { get; set; }
        public string? ApprovedByName { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public string? ApprovalNotes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CreateOvertimeDto
    {
        public DateTime Date { get; set; }
        public TimeSpan Hours { get; set; }
        public string? Reason { get; set; }
        public int Type { get; set; } = 1; // Regular
    }

    public class ApproveOvertimeDto
    {
        public string? ApprovalNotes { get; set; }
    }
}
