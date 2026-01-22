using System;
using System.ComponentModel.DataAnnotations;

namespace ServerSide.DAL.Domain
{
    public class LeaveBalance
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }
        public User? User { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        public int Days { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
