using Microsoft.EntityFrameworkCore;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Services
{
    public class LeaveService : BaseService<Leave>, ILeaveService
    {
        private readonly ILeaveRepository _leaveRepository;
        private readonly IUserRepository _userRepository;

        public LeaveService(ILeaveRepository leaveRepository, IUnitOfWork unitOfWork, IUserRepository userRepository) 
            : base(leaveRepository, unitOfWork)
        {
            _leaveRepository = leaveRepository;
            _userRepository = userRepository;
        }

        protected override Expression<Func<Leave, bool>> GetIdFilterExpression(int id)
            => leave => leave.Id == id;

        public async Task<IEnumerable<LeaveDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var leaves = await GetAllEntitiesAsync(
                include: query => query.Include(l => l.Employee)
            );

            return leaves.Select(l => MapToDto(l, l.Employee)).ToList();
        }

        public async Task<LeaveDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var leave = await GetEntityByIdAsync(
                id,
                include: query => query.Include(l => l.Employee)
            );

            if (leave == null) return null;

            return MapToDto(leave, leave.Employee);
        }

        public async Task<LeaveDto?> CreateAsync(LeaveDto createLeaveDto, CancellationToken cancellationToken = default)
        {
            var employee = await _userRepository.GetByIdAsync(createLeaveDto.EmployeeId, cancellationToken);
            if (employee == null)
                return null;

            var leave = new Leave
            {
                Name = createLeaveDto.Name,
                Description = createLeaveDto.Description ?? string.Empty,
                EmployeeId = createLeaveDto.EmployeeId,
                IsActive = createLeaveDto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            await _leaveRepository.Create(leave);
            var saved = await UnitOfWork.SaveChangesAsync(cancellationToken);

            if (!saved) return null;

            return MapToDto(leave, employee);
        }

        public async Task<bool> UpdateAsync(int id, LeaveDto updateLeaveDto, CancellationToken cancellationToken = default)
        {
            var leave = await GetEntityByIdAsync(id);
            if (leave == null) return false;

            if (updateLeaveDto.EmployeeId > 0)
            {
                var employee = await _userRepository.GetByIdAsync(updateLeaveDto.EmployeeId, cancellationToken);
                if (employee == null) return false;
                leave.EmployeeId = updateLeaveDto.EmployeeId;
            }

            if (!string.IsNullOrEmpty(updateLeaveDto.Name))
                leave.Name = updateLeaveDto.Name;

            if (updateLeaveDto.Description != null)
                leave.Description = updateLeaveDto.Description;

            leave.IsActive = updateLeaveDto.IsActive;

            return await UpdateEntityAsync(leave, cancellationToken);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var leave = await GetEntityByIdAsync(id);
            if (leave == null) return false;

            await _leaveRepository.Remove(leave);
            return await UnitOfWork.SaveChangesAsync(cancellationToken);
        }

        private static LeaveDto MapToDto(Leave leave, User? employee)
        {
            return new LeaveDto
            {
                Id = leave.Id,
                Name = leave.Name,
                Description = leave.Description,
                IsActive = leave.IsActive,
                EmployeeId = leave.EmployeeId,
                CreatedAt = leave.CreatedAt,
                Employee = employee == null ? null : new EmployeeDto
                {
                    Id = employee.Id,
                    Name = employee.Name
                }
            };
        }
    }
}
