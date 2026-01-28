using System;
using System.ComponentModel.DataAnnotations;

namespace ServerSide.DAL.Domain
{
    public class Holiday
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime Date { get; set; }
        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

