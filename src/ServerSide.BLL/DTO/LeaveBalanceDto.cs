using System;

namespace ServerSide.BLL.DTO
{
    public class LeaveBalanceDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int TotalDays { get; set; }
        public int UsedDays { get; set; }
        public int AvailableDay { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
