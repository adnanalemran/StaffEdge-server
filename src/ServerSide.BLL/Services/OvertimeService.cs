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
    public class OvertimeService : IOvertimeService
    {
        private readonly IOvertimeRepository _overtimeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public OvertimeService(IOvertimeRepository overtimeRepository, IUnitOfWork unitOfWork)
        {
            _overtimeRepository = overtimeRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<OvertimeDto?> CreateAsync(int employeeId, CreateOvertimeDto dto, CancellationToken cancellationToken = default)
        {
            var overtime = new Overtime
            {
                EmployeeId = employeeId,
                Date = dto.Date.Date,
                Hours = dto.Hours,
                Reason = dto.Reason?.Trim(),
                Type = (OvertimeType)dto.Type,
                Status = ApprovalStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _overtimeRepository.Create(overtime);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(overtime.Id, cancellationToken);
        }

        public async Task<OvertimeDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var overtimes = await _overtimeRepository.GetAll(o => o.Id == id, null);
            var overtime = overtimes.FirstOrDefault();
            return overtime == null ? null : MapToDto(overtime);
        }

        public async Task<List<OvertimeDto>> GetByEmployeeAsync(int employeeId, DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default)
        {
            var overtimes = await _overtimeRepository.GetByEmployeeAsync(employeeId, startDate, endDate, cancellationToken);
            return overtimes.Select(MapToDto).ToList();
        }

        public async Task<List<OvertimeDto>> GetPendingAsync(CancellationToken cancellationToken = default)
        {
            var overtimes = await _overtimeRepository.GetPendingAsync(cancellationToken);
            return overtimes.Select(MapToDto).ToList();
        }

        public async Task<List<OvertimeDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var overtimes = await _overtimeRepository.GetAll(null, null);
            return overtimes.Select(MapToDto).ToList();
        }

        public async Task<bool> ApproveAsync(int id, int approverId, ApproveOvertimeDto dto, CancellationToken cancellationToken = default)
        {
            var overtimes = await _overtimeRepository.GetAll(o => o.Id == id, null);
            var overtime = overtimes.FirstOrDefault();
            if (overtime == null) return false;

            overtime.Status = ApprovalStatus.Approved;
            overtime.ApprovedById = approverId;
            overtime.ApprovedAt = DateTime.UtcNow;
            overtime.ApprovalNotes = dto.ApprovalNotes?.Trim();
            overtime.UpdatedAt = DateTime.UtcNow;

            await _overtimeRepository.Update(overtime, cancellationToken);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> RejectAsync(int id, int approverId, string? reason, CancellationToken cancellationToken = default)
        {
            var overtimes = await _overtimeRepository.GetAll(o => o.Id == id, null);
            var overtime = overtimes.FirstOrDefault();
            if (overtime == null) return false;

            overtime.Status = ApprovalStatus.Rejected;
            overtime.ApprovedById = approverId;
            overtime.ApprovedAt = DateTime.UtcNow;
            overtime.ApprovalNotes = reason?.Trim();
            overtime.UpdatedAt = DateTime.UtcNow;

            await _overtimeRepository.Update(overtime, cancellationToken);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var overtimes = await _overtimeRepository.GetAll(o => o.Id == id, null);
            var overtime = overtimes.FirstOrDefault();
            if (overtime == null) return false;

            await _overtimeRepository.Remove(overtime);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }

        private static OvertimeDto MapToDto(Overtime overtime)
        {
            return new OvertimeDto
            {
                Id = overtime.Id,
                EmployeeId = overtime.EmployeeId,
                EmployeeName = overtime.Employee?.Name,
                Date = overtime.Date,
                Hours = overtime.Hours,
                Reason = overtime.Reason,
                Type = (int)overtime.Type,
                TypeName = overtime.Type.ToString(),
                Status = (int)overtime.Status,
                StatusName = overtime.Status.ToString(),
                ApprovedById = overtime.ApprovedById,
                ApprovedByName = overtime.ApprovedBy?.Name,
                ApprovedAt = overtime.ApprovedAt,
                ApprovalNotes = overtime.ApprovalNotes,
                CreatedAt = overtime.CreatedAt,
                UpdatedAt = overtime.UpdatedAt
            };
        }
    }
}
