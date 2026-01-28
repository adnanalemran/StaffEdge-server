using System;
using System.ComponentModel.DataAnnotations;

namespace ServerSide.DAL.Domain
{
    /// <summary>
    /// Represents an employee performance review/evaluation
    /// </summary>
    public class PerformanceReview
    {
        public int Id { get; set; }
        
        [Required]
        public int EmployeeId { get; set; }
        public User? Employee { get; set; }
        
        [Required]
        public int ReviewerId { get; set; } // Admin/Manager who conducted the review
        public User? Reviewer { get; set; }
        
        [Required]
        public DateTime ReviewDate { get; set; }
        
        [Required]
        [MaxLength(500)]
        public string ReviewPeriod { get; set; } = string.Empty; // e.g., "Q1 2024", "Annual 2024"
        
        [MaxLength(2000)]
        public string? Strengths { get; set; }
        
        [MaxLength(2000)]
        public string? AreasForImprovement { get; set; }
        
        [MaxLength(2000)]
        public string? Goals { get; set; }
        
        [MaxLength(2000)]
        public string? Comments { get; set; }
        
        public decimal? OverallRating { get; set; } // 1.0 to 5.0
        
        public ReviewStatus Status { get; set; } = ReviewStatus.Draft;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
    
    public enum ReviewStatus
    {
        Draft = 1,
        Completed = 2,
        Acknowledged = 3 // Employee has acknowledged the review
    }
}
