using System.ComponentModel.DataAnnotations;

namespace ServerSide.BLL.DTO
{
    public class AllocateLeaveBalanceDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public int LeaveBalanceId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Total days must be greater than 0")]
        public int TotalDays { get; set; }
    }
}
