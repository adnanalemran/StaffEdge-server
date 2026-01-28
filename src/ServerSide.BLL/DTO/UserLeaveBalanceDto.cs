using System;

namespace ServerSide.BLL.DTO
{
    public class UserLeaveBalanceDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public int LeaveBalanceId { get; set; }
        public string? LeaveBalanceName { get; set; }
        public int TotalDays { get; set; }
        public int UsedDays { get; set; }
        public int AvailableDays { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
