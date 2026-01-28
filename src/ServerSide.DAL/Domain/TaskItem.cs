using System;
using System.ComponentModel.DataAnnotations;

namespace ServerSide.DAL.Domain
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Status { get; set; } = "todo"; // todo, in progress, done, etc.

        [MaxLength(50)]
        public string Label { get; set; } = "feature"; // bug, feature, doc, etc.

        [MaxLength(20)]
        public string Priority { get; set; } = "medium"; // low, medium, high

        [MaxLength(500)]
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

        // Link to user
        public int UserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}

