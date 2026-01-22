using System.ComponentModel.DataAnnotations;

namespace ServerSide.BLL.DTO
{
    public class ApproveLeaveDto
    {
        [MaxLength(500, ErrorMessage = "Comments cannot exceed 500 characters")]
        public string? Comments { get; set; }
    }
}
