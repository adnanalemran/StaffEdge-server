using System;
using System.ComponentModel.DataAnnotations;

namespace ServerSide.BLL.DTO
{
    public class BookmarkDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Url { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(500)]
        public string? Icon { get; set; }

        [MaxLength(100)]
        public string? Category { get; set; }

        public int? Order { get; set; }

        public int UserId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
