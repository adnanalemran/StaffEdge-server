using System;

namespace ServerSide.BLL.DTO
{
    public class NotificationDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Message { get; set; }
        public int Type { get; set; }
        public string? TypeName { get; set; }
        public string? RelatedEntityType { get; set; }
        public int? RelatedEntityId { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ReadAt { get; set; }
    }

    public class CreateNotificationDto
    {
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Message { get; set; }
        public int Type { get; set; } = 1; // Info
        public string? RelatedEntityType { get; set; }
        public int? RelatedEntityId { get; set; }
    }
}
