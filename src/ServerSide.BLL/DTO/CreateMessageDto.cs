using System.ComponentModel.DataAnnotations;

namespace ServerSide.BLL.DTO
{
    public class CreateMessageDto
    {
        [Required]
        public int RecipientId { get; set; }

        [Required]
        [MaxLength(2000)]
        public string Content { get; set; } = string.Empty;
    }
}

