using System;
using System.Collections.Generic;

namespace ServerSide.BLL.DTO
{
    public class UserLeaveBalanceResponseDto
    {
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public IEnumerable<UserLeaveBalanceWithTypeDto> Balances { get; set; } = new List<UserLeaveBalanceWithTypeDto>();
    }

    public class UserLeaveBalanceWithTypeDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public int LeaveBalanceId { get; set; }
        public int TotalDays { get; set; }
        public int UsedDays { get; set; }
        public int AvailableDays { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public LeaveBalanceDto LeaveBalance { get; set; } = null!;
    }
}
