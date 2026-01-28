using System;
using System.ComponentModel.DataAnnotations;

namespace ServerSide.DAL.Domain
{
    public class Announcement
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public int AuthorId { get; set; }

        [MaxLength(100)]
        public string? AuthorName { get; set; }

        [MaxLength(20)]
        public string Priority { get; set; } = "medium"; // low | medium | high

        public bool IsActive { get; set; } = true;

        [MaxLength(20)]
        public string TargetAudience { get; set; } = "all"; // all | admin | employee

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}

