using System;
using System.ComponentModel.DataAnnotations;

namespace ServerSide.BLL.DTO
{
    public class TaskDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Status { get; set; } = "todo";

        [MaxLength(50)]
        public string Label { get; set; } = "feature";

        [MaxLength(20)]
        public string Priority { get; set; } = "medium";

        [MaxLength(500)]
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

        public int UserId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}

