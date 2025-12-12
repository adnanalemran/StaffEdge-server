using System;
using System.ComponentModel.DataAnnotations;

namespace ServerSide.DAL.Domain
{
    public class Leave
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int EmployeeId { get; set; }

        public bool IsActive { get; set; }

        public User? Employee { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
