using System;
using System.ComponentModel.DataAnnotations;

namespace ServerSide.DAL.Domain
{
    /// <summary>
    /// Represents an in-app notification for users
    /// </summary>
    public class Notification
    {
        public int Id { get; set; }
        
        [Required]
        public int UserId { get; set; }
        public User? User { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [MaxLength(1000)]
        public string? Message { get; set; }
        
        public NotificationType Type { get; set; } = NotificationType.Info;
        
        public string? RelatedEntityType { get; set; } // e.g., "Leave", "Announcement", "Task"
        
        public int? RelatedEntityId { get; set; }
        
        public bool IsRead { get; set; } = false;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ReadAt { get; set; }
        
        // Soft delete & auditing
        public bool IsDeleted { get; set; } = false;
        public DateTime? UpdatedAt { get; set; }
    }
    
    public enum NotificationType
    {
        Info = 1,
        Success = 2,
        Warning = 3,
        Error = 4,
        LeaveApproved = 5,
        LeaveRejected = 6,
        LeavePending = 7,
        Announcement = 8,
        TaskAssigned = 9,
        ReviewCompleted = 10,
        ChatMessage = 11
    }
}
