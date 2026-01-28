using System;
using System.ComponentModel.DataAnnotations;

namespace ServerSide.BLL.DTO
{
    public class ApplyLeaveDto
    {
        [Required(ErrorMessage = "Leave Balance ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Leave Balance ID")]
        public int LeaveBalanceId { get; set; }

        [Required(ErrorMessage = "Start Date is required")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End Date is required")]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Reason is required")]
        [MaxLength(500, ErrorMessage = "Reason cannot exceed 500 characters")]
        public string Reason { get; set; } = string.Empty;

        [MaxLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string? Description { get; set; }
    }
}
