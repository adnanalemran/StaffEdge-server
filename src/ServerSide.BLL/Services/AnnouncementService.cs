using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;

namespace ServerSide.BLL.Services
{
    public class AnnouncementService : BaseService<Announcement>, IAnnouncementService
    {
        private readonly IAnnouncementRepository _announcementRepository;
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;

        public AnnouncementService(
            IAnnouncementRepository announcementRepository,
            IUserRepository userRepository,
            IEmailService emailService,
            IUnitOfWork unitOfWork
        ) : base(announcementRepository, unitOfWork)
        {
            _announcementRepository = announcementRepository;
            _userRepository = userRepository;
            _emailService = emailService;
        }

        protected override Expression<Func<Announcement, bool>> GetIdFilterExpression(int id)
            => a => a.Id == id;

        public async Task<IEnumerable<AnnouncementDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var data = await _announcementRepository.GetAllAsync(cancellationToken);
            if (data == null) return new List<AnnouncementDto>();
            
            return data
                .Where(a => a != null)
                .OrderByDescending(a => a.CreatedAt)
                .Select(MapToDto);
        }

        public async Task<AnnouncementDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await GetEntityByIdAsync(id);
            return entity == null ? null : MapToDto(entity);
        }

        public async Task<bool> CreateAsync(AnnouncementDto announcementDto, CancellationToken cancellationToken = default)
        {
            var entity = new Announcement
            {
                Title = announcementDto.Title,
                Content = announcementDto.Content,
                AuthorId = announcementDto.AuthorId,
                AuthorName = announcementDto.AuthorName,
                Priority = string.IsNullOrWhiteSpace(announcementDto.Priority) ? "medium" : announcementDto.Priority,
                IsActive = announcementDto.IsActive,
                TargetAudience = string.IsNullOrWhiteSpace(announcementDto.TargetAudience)
                    ? "all"
                    : announcementDto.TargetAudience,
                CreatedAt = DateTime.UtcNow
            };

            var result = await CreateEntityAsync(entity, cancellationToken);

            if (result)
            {
                announcementDto.Id = entity.Id;
                announcementDto.CreatedAt = entity.CreatedAt;

                // After saving, send email notifications to all active employees
                await NotifyActiveEmployeesAsync(entity, cancellationToken);
            }

            return result;
        }

        public async Task<bool> UpdateAsync(int id, AnnouncementDto announcementDto, CancellationToken cancellationToken = default)
        {
            var entity = await GetEntityByIdAsync(id);
            if (entity == null) return false;

            entity.Title = announcementDto.Title;
            entity.Content = announcementDto.Content;
            entity.Priority = string.IsNullOrWhiteSpace(announcementDto.Priority) ? "medium" : announcementDto.Priority;
            entity.IsActive = announcementDto.IsActive;
            entity.TargetAudience = string.IsNullOrWhiteSpace(announcementDto.TargetAudience)
                ? "all"
                : announcementDto.TargetAudience;
            entity.UpdatedAt = DateTime.UtcNow;

            var updated = await UpdateEntityAsync(entity, cancellationToken);

            if (updated)
            {
                announcementDto.UpdatedAt = entity.UpdatedAt;
            }

            return updated;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await GetEntityByIdAsync(id);
            if (entity == null) return false;
            return await DeleteEntityAsync(entity, cancellationToken);
        }

        public async Task<bool> ToggleStatusAsync(int id, CancellationToken cancellationToken = default)
        {
            return await TogglePropertyAsync(id, a => a.IsActive = !a.IsActive, cancellationToken);
        }

        private static AnnouncementDto MapToDto(Announcement entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }

            return new AnnouncementDto
            {
                Id = entity.Id,
                Title = entity.Title ?? string.Empty,
                Content = entity.Content ?? string.Empty,
                AuthorId = entity.AuthorId,
                AuthorName = entity.AuthorName ?? string.Empty,
                Priority = entity.Priority ?? "medium",
                IsActive = entity.IsActive,
                TargetAudience = entity.TargetAudience ?? "all",
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }

        private async Task NotifyActiveEmployeesAsync(Announcement announcement, CancellationToken cancellationToken)
        {
            // Fetch active employees
            var users = await _userRepository.GetAllAsync(cancellationToken);
            var activeEmployees = users
                .Where(u => u.IsActive && u.UserRole == Role.Employee)
                .ToList();

            if (!activeEmployees.Any()) return;

            var subject = $"New Announcement: {announcement.Title}";
            var body = announcement.Content;

            foreach (var user in activeEmployees)
            {
                if (string.IsNullOrWhiteSpace(user.Email)) continue;
                await _emailService.SendEmailAsync(user.Email, subject, body, true, cancellationToken);
            }
        }
    }
}

