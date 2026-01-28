using System;
using System.Collections.Generic;
using System.Text;
using ServerSide.DAL.Domain;

namespace ServerSide.BLL.DTO
{
    public class LeaveDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? EmployeeEmail { get; set; }
        public int LeaveBalanceId { get; set; }
        public string? LeaveBalanceName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int NumberOfDays { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string? Description { get; set; }
        public LeaveStatus Status { get; set; }
        public string StatusName => Status.ToString();
        public string? RejectionReason { get; set; }
        public int? ApprovedBy { get; set; }
        public string? ApproverName { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class EmployeeDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }
}
