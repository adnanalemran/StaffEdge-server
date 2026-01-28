using System.ComponentModel.DataAnnotations;

namespace ServerSide.BLL.DTO
{
    public class UpdateMessageDto
    {
        [Required]
        [MaxLength(2000)]
        public string Content { get; set; } = string.Empty;
    }
}

