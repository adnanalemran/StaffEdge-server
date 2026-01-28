using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IUnitOfWork _unitOfWork;

        public NotificationService(INotificationRepository notificationRepository, IUnitOfWork unitOfWork)
        {
            _notificationRepository = notificationRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<NotificationDto> CreateAsync(CreateNotificationDto dto, CancellationToken cancellationToken = default)
        {
            var notification = new Notification
            {
                UserId = dto.UserId,
                Title = dto.Title.Trim(),
                Message = dto.Message?.Trim(),
                Type = (NotificationType)dto.Type,
                RelatedEntityType = dto.RelatedEntityType?.Trim(),
                RelatedEntityId = dto.RelatedEntityId,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            await _notificationRepository.Create(notification);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return MapToDto(notification);
        }

        public async Task<List<NotificationDto>> GetByUserAsync(int userId, bool? isRead = null, CancellationToken cancellationToken = default)
        {
            var notifications = await _notificationRepository.GetByUserAsync(userId, isRead, cancellationToken);
            return notifications.Select(MapToDto).ToList();
        }

        public async Task<int> GetUnreadCountAsync(int userId, CancellationToken cancellationToken = default)
        {
            return await _notificationRepository.GetUnreadCountAsync(userId, cancellationToken);
        }

        public async Task<bool> MarkAsReadAsync(int id, int userId, CancellationToken cancellationToken = default)
        {
            var notifications = await _notificationRepository.GetAll(n => n.Id == id && n.UserId == userId, null);
            var notification = notifications.FirstOrDefault();
            if (notification == null || notification.IsRead) return false;

            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
            // Detach navigation to avoid duplicate User tracking
            notification.User = null;

            await _notificationRepository.Update(notification, cancellationToken);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> MarkAllAsReadAsync(int userId, CancellationToken cancellationToken = default)
        {
            var notifications = await _notificationRepository.GetByUserAsync(userId, false, cancellationToken);
            if (!notifications.Any()) return true;

            foreach (var notification in notifications)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;
                // Detach navigation to avoid duplicate User tracking
                notification.User = null;
                await _notificationRepository.Update(notification, cancellationToken);
            }

            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> DeleteAsync(int id, int userId, CancellationToken cancellationToken = default)
        {
            var notifications = await _notificationRepository.GetAll(n => n.Id == id && n.UserId == userId, null);
            var notification = notifications.FirstOrDefault();
            if (notification == null) return false;

            // Soft delete instead of physical removal
            notification.IsDeleted = true;
            notification.UpdatedAt = DateTime.UtcNow;

            await _notificationRepository.Update(notification, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }

        private static NotificationDto MapToDto(Notification notification)
        {
            return new NotificationDto
            {
                Id = notification.Id,
                UserId = notification.UserId,
                Title = notification.Title,
                Message = notification.Message,
                Type = (int)notification.Type,
                TypeName = notification.Type.ToString(),
                RelatedEntityType = notification.RelatedEntityType,
                RelatedEntityId = notification.RelatedEntityId,
                IsRead = notification.IsRead,
                CreatedAt = notification.CreatedAt,
                ReadAt = notification.ReadAt
            };
        }
    }
}
