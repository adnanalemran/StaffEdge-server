using System;
using System.ComponentModel.DataAnnotations;

namespace ServerSide.BLL.DTO
{
    public class AnnouncementDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public int AuthorId { get; set; }

        public string? AuthorName { get; set; }

        [MaxLength(20)]
        public string Priority { get; set; } = "medium";

        public bool IsActive { get; set; } = true;

        [MaxLength(20)]
        public string TargetAudience { get; set; } = "all";

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}

