using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System.Linq;
using System.Linq.Expressions;
using System;

namespace ServerSide.BLL.Services
{
    /// <summary>
    /// Business-logic service for managing workdays / weekends.
    /// </summary>
    public class WorkdayService : BaseService<WorkDay>, IWorkDayService
    {
        private readonly IWorkdayRepository _workdayRepository;

        public WorkdayService(IWorkdayRepository workdayRepository, IUnitOfWork unitOfWork)
            : base(workdayRepository, unitOfWork)
        {
            _workdayRepository = workdayRepository;
        }

        protected override Expression<Func<WorkDay, bool>> GetIdFilterExpression(int id)
            => workday => workday.Id == id;

        public async Task<IEnumerable<WorkdayDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var workdays = await _workdayRepository.GetAllAsync(cancellationToken);
            return workdays.Select(MapToDto);
        }

        public async Task<WorkdayDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var workday = await _workdayRepository.GetByIdAsync(id, cancellationToken);
            return workday == null ? null : MapToDto(workday);
        }

        public async Task<bool> CreateAsync(CreateWorkDayDto createWorkDayDto, CancellationToken cancellationToken = default)
        {
            // Ensure Name is never null/empty to satisfy DB NOT NULL constraint
            var name = string.IsNullOrWhiteSpace(createWorkDayDto.Name)
                ? "Workday"
                : createWorkDayDto.Name.Trim();

            var workday = new WorkDay
            {
                Name = name,
                IsActive = createWorkDayDto.IsActive
            };

            await _workdayRepository.AddAsync(workday, cancellationToken);
            return await UnitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> UpdateAsync(int id, UpdateWorkDayDto updateWorkDayDto, CancellationToken cancellationToken = default)
        {
            var workday = await _workdayRepository.GetByIdAsync(id, cancellationToken);
            if (workday == null) return false;

            if (!string.IsNullOrWhiteSpace(updateWorkDayDto.Name)) 
                workday.Name = updateWorkDayDto.Name.Trim();
            if (updateWorkDayDto.IsActive.HasValue) 
                workday.IsActive = updateWorkDayDto.IsActive.Value;

            await _workdayRepository.UpdateAsync(workday, cancellationToken);
            return await UnitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            await _workdayRepository.DeleteAsync(id, cancellationToken);
            return await UnitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> ToggleStatusAsync(int id, CancellationToken cancellationToken = default)
        {
            return await TogglePropertyAsync(id, workday => workday.IsActive = !workday.IsActive, cancellationToken);
        }

        private static WorkdayDto MapToDto(WorkDay workday)
        {
            return new WorkdayDto
            {
                Id = workday.Id,
                Name = workday.Name,
                IsActive = workday.IsActive
            };
        }
    }
}

