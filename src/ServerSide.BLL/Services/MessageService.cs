using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;

namespace ServerSide.BLL.Services
{
    public class MessageService : BaseService<Message>, IMessageService
    {
        private readonly IMessageRepository _messageRepository;
        private readonly INotificationService _notificationService;

        public MessageService(IMessageRepository messageRepository, IUnitOfWork unitOfWork, INotificationService notificationService)
            : base(messageRepository, unitOfWork)
        {
            _messageRepository = messageRepository;
            _notificationService = notificationService;
        }

        protected override System.Linq.Expressions.Expression<Func<Message, bool>> GetIdFilterExpression(int id)
            => m => m.Id == id;

        public async Task<IEnumerable<MessageDto>> GetThreadAsync(int userId, int otherUserId, CancellationToken cancellationToken = default)
        {
            var messages = await _messageRepository.GetThreadAsync(userId, otherUserId, cancellationToken);
            return messages.Select(MapToDto);
        }

        public async Task<MessageDto> SendAsync(int senderId, CreateMessageDto dto, CancellationToken cancellationToken = default)
        {
            var entity = new Message
            {
                SenderId = senderId,
                RecipientId = dto.RecipientId,
                Content = dto.Content.Trim(),
                SentAt = DateTime.UtcNow,
                IsRead = false
            };

            await _messageRepository.AddAsync(entity, cancellationToken);
            await UnitOfWork.SaveChangesAsync(cancellationToken);

            // Create a notification for the recipient (unseen until they read)
            var preview = entity.Content.Length > 80
                ? entity.Content.Substring(0, 77) + "..."
                : entity.Content;

            await _notificationService.CreateAsync(new CreateNotificationDto
            {
                UserId = entity.RecipientId,
                Title = "New message",
                Message = preview,
                Type = (int)NotificationType.ChatMessage,
                RelatedEntityType = "Message",
                RelatedEntityId = entity.Id
            }, cancellationToken);

            return MapToDto(entity);
        }

        public async Task<MessageDto?> UpdateAsync(int id, int userId, UpdateMessageDto dto, CancellationToken cancellationToken = default)
        {
            var existing = await _messageRepository.GetByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                return null;
            }

            // Only sender can edit
            if (existing.SenderId != userId)
            {
                return null;
            }

            existing.Content = dto.Content.Trim();

            // Attach and update using base repository method
            await _messageRepository.Update(existing, cancellationToken);
            await UnitOfWork.SaveChangesAsync(cancellationToken);

            return MapToDto(existing);
        }

        public async Task<bool> DeleteAsync(int id, int userId, CancellationToken cancellationToken = default)
        {
            var existing = await _messageRepository.GetByIdAsync(id, cancellationToken);
            if (existing == null || existing.SenderId != userId)
            {
                return false;
            }

            await _messageRepository.DeleteAsync(id, cancellationToken);
            return await UnitOfWork.SaveChangesAsync(cancellationToken);
        }

        private static MessageDto MapToDto(Message entity)
        {
            return new MessageDto
            {
                Id = entity.Id,
                SenderId = entity.SenderId,
                RecipientId = entity.RecipientId,
                Content = entity.Content,
                SentAt = entity.SentAt,
                IsRead = entity.IsRead
            };
        }
    }
}

