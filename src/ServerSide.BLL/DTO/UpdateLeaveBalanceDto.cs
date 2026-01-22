using System.ComponentModel.DataAnnotations;

namespace ServerSide.BLL.DTO
{
    public class UpdateLeaveBalanceDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Invalid User ID")]
        public int? UserId { get; set; }

        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        [MinLength(2, ErrorMessage = "Name must be at least 2 characters")]
        public string? Name { get; set; }

        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Days must be at least 1")]
        public int? Days { get; set; }
    }
}
