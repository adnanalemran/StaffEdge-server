using StaffEdge.BLL.DTO;
using StaffEdge.BLL.Interface;
using StaffEdge.DAL.Domain;
using StaffEdge.DAL.Interface;
using System.Linq;

namespace StaffEdge.BLL.Services
{
    /// <summary>
    /// Business-logic service for managing workdays / weekends.
    /// Mirrors the behavior of <see cref="GenderService"/> but for <see cref="WorkDay"/>.
    /// </summary>
    public class WorkdayService : IWorkDayService
    {
        private readonly IWorkdayRepository _workdayRepository;
        private readonly IUnitOfWork _unitOfWork;

        public WorkdayService(IWorkdayRepository workdayRepository, IUnitOfWork unitOfWork)
        {
            _workdayRepository = workdayRepository;
            _unitOfWork = unitOfWork;
        }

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

        public async Task<bool> CreateAsync(CreateGenderDto createGenderDto, CancellationToken cancellationToken = default)
        {
            var workday = new WorkDay
            {
                Name = createGenderDto.Name,
                IsActive = createGenderDto.IsActive
            };

            await _workdayRepository.AddAsync(workday, cancellationToken);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> UpdateAsync(int id, UpdateGenderDto updateGenderDto, CancellationToken cancellationToken = default)
        {
            var workday = await _workdayRepository.GetByIdAsync(id, cancellationToken);
            if (workday == null) return false;

            if (!string.IsNullOrEmpty(updateGenderDto.Name)) workday.Name = updateGenderDto.Name;
            if (updateGenderDto.IsActive.HasValue) workday.IsActive = updateGenderDto.IsActive.Value;

            await _workdayRepository.UpdateAsync(workday, cancellationToken);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            await _workdayRepository.DeleteAsync(id, cancellationToken);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> ToggleStatusAsync(int id, CancellationToken cancellationToken = default)
        {
            var workday = await _workdayRepository.GetByIdAsync(id, cancellationToken);
            if (workday == null) return false;

            workday.IsActive = !workday.IsActive;

            await _workdayRepository.UpdateAsync(workday, cancellationToken);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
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
