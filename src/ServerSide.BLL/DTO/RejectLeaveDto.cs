using System.ComponentModel.DataAnnotations;

namespace ServerSide.BLL.DTO
{
    public class RejectLeaveDto
    {
        [Required(ErrorMessage = "Rejection reason is required")]
        [MaxLength(500, ErrorMessage = "Rejection reason cannot exceed 500 characters")]
        public string RejectionReason { get; set; } = string.Empty;
    }
}
