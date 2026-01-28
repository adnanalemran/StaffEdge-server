using System;
using System.ComponentModel.DataAnnotations;

namespace ServerSide.DAL.Domain
{
    /// <summary>
    /// Represents a work sheet record for tracking employee work hours and tasks
    /// </summary>
    public class WorkSheet
    {
        public int Id { get; set; }
        
        [Required]
        public int EmployeeId { get; set; }
        public User? Employee { get; set; }
        
        [Required]
        public DateTime Date { get; set; }
        
        [Required]
        [MaxLength(500)]
        public string Task { get; set; } = string.Empty;
        
        [Required]
        public decimal WorkingHours { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string WorkLocation { get; set; } = "office"; // office, remote
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        
        public int? CreatedBy { get; set; }
        public User? Creator { get; set; }
    }
}
