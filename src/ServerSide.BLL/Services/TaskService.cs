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
    public class TaskService : BaseService<TaskItem>, ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository, IUnitOfWork unitOfWork)
            : base(taskRepository, unitOfWork)
        {
            _taskRepository = taskRepository;
        }

        protected override Expression<Func<TaskItem, bool>> GetIdFilterExpression(int id)
            => t => t.Id == id;

        public async Task<IEnumerable<TaskDto>> GetByUserAsync(int userId, CancellationToken cancellationToken = default)
        {
            var tasks = await _taskRepository.GetByUserAsync(userId, cancellationToken);
            return tasks.Select(MapToDto);
        }

        public async Task<TaskDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await _taskRepository.GetByIdAsync(id, cancellationToken);
            return entity == null ? null : MapToDto(entity);
        }

        public async Task<bool> CreateAsync(TaskDto taskDto, CancellationToken cancellationToken = default)
        {
            var entity = new TaskItem
            {
                Title = taskDto.Title,
                Status = string.IsNullOrWhiteSpace(taskDto.Status) ? "todo" : taskDto.Status,
                Label = string.IsNullOrWhiteSpace(taskDto.Label) ? "feature" : taskDto.Label,
                Priority = string.IsNullOrWhiteSpace(taskDto.Priority) ? "medium" : taskDto.Priority,
                Description = taskDto.Description,
                DueDate = taskDto.DueDate,
                UserId = taskDto.UserId,
                CreatedAt = DateTime.UtcNow
            };

            await _taskRepository.AddAsync(entity, cancellationToken);
            var saved = await UnitOfWork.SaveChangesAsync(cancellationToken);

            if (saved)
            {
                taskDto.Id = entity.Id;
                taskDto.CreatedAt = entity.CreatedAt;
            }

            return saved;
        }

        public async Task<bool> UpdateAsync(int id, TaskDto taskDto, CancellationToken cancellationToken = default)
        {
            var entity = await _taskRepository.GetByIdAsync(id, cancellationToken);
            if (entity == null) return false;

            entity.Title = taskDto.Title;
            entity.Status = string.IsNullOrWhiteSpace(taskDto.Status) ? entity.Status : taskDto.Status;
            entity.Label = string.IsNullOrWhiteSpace(taskDto.Label) ? entity.Label : taskDto.Label;
            entity.Priority = string.IsNullOrWhiteSpace(taskDto.Priority) ? entity.Priority : taskDto.Priority;
            entity.Description = taskDto.Description;
            entity.DueDate = taskDto.DueDate;
            entity.UpdatedAt = DateTime.UtcNow;

            await _taskRepository.UpdateAsync(entity, cancellationToken);
            var saved = await UnitOfWork.SaveChangesAsync(cancellationToken);

            if (saved)
            {
                taskDto.UpdatedAt = entity.UpdatedAt;
            }

            return saved;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            await _taskRepository.DeleteAsync(id, cancellationToken);
            return await UnitOfWork.SaveChangesAsync(cancellationToken);
        }

        private static TaskDto MapToDto(TaskItem entity)
        {
            return new TaskDto
            {
                Id = entity.Id,
                Title = entity.Title,
                Status = entity.Status,
                Label = entity.Label,
                Priority = entity.Priority,
                Description = entity.Description,
                DueDate = entity.DueDate,
                UserId = entity.UserId,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }
    }
}

