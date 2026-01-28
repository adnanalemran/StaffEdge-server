using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace ServerSide.BLL.Services
{
    public class LeaveBalanceService : BaseService<LeaveBalance>, ILeaveBalanceService
    {
        private readonly ILeaveBalanceRepository _leaveBalanceRepository;
        private readonly IUserRepository _userRepository;

        public LeaveBalanceService(ILeaveBalanceRepository leaveBalanceRepository, IUnitOfWork unitOfWork, IUserRepository userRepository)
            : base(leaveBalanceRepository, unitOfWork)
        {
            _leaveBalanceRepository = leaveBalanceRepository;
            _userRepository = userRepository;
        }

        protected override Expression<Func<LeaveBalance, bool>> GetIdFilterExpression(int id)
            => leaveBalance => leaveBalance.Id == id;

        public async Task<LeaveBalanceDto?> CreateAsync(CreateLeaveBalanceDto createLeaveBalanceDto, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetByIdAsync(createLeaveBalanceDto.UserId, cancellationToken);
            if (user == null)
                return null;

            var leaveBalance = new LeaveBalance
            {
                UserId = createLeaveBalanceDto.UserId,
                Name = createLeaveBalanceDto.Name,
                Description = createLeaveBalanceDto.Description,
                TotalDays = createLeaveBalanceDto.TotalDays,
                UsedDays = 0,
                AvailableDay = createLeaveBalanceDto.TotalDays,
                CreatedAt = DateTime.UtcNow
            };

            await _leaveBalanceRepository.Create(leaveBalance);
            
            try
            {
                var saved = await UnitOfWork.SaveChangesAsync(cancellationToken);
                if (!saved) return null;
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
            {
                // Re-throw with more context
                throw new InvalidOperationException($"Database error while creating leave balance: {ex.InnerException?.Message ?? ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error while creating leave balance: {ex.Message}", ex);
            }

            return MapToDto(leaveBalance, user);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var leaveBalance = await GetEntityByIdAsync(id);
            if (leaveBalance == null) return false;
            
            await _leaveBalanceRepository.Remove(leaveBalance);
            return await UnitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<LeaveBalanceDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var leaveBalances = await GetAllEntitiesAsync(
                include: query => query.Include(lb => lb.User)
            );

            return leaveBalances.Select(lb => MapToDto(lb, lb.User)).ToList();
        }

        public async Task<LeaveBalanceDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var leaveBalance = await GetEntityByIdAsync(
                id, 
                include: query => query.Include(lb => lb.User)
            );

            if (leaveBalance == null) return null;

            return MapToDto(leaveBalance, leaveBalance.User);
        }

        public async Task<bool> UpdateAsync(int id, UpdateLeaveBalanceDto updateLeaveBalanceDto, CancellationToken cancellationToken = default)
        {
            var leaveBalance = await GetEntityByIdAsync(id);
            if (leaveBalance == null) return false;

            if (updateLeaveBalanceDto.UserId.HasValue)
            {
                var user = await _userRepository.GetByIdAsync(updateLeaveBalanceDto.UserId.Value, cancellationToken);
                if (user == null) return false;
                leaveBalance.UserId = updateLeaveBalanceDto.UserId.Value;
            }

            if (!string.IsNullOrEmpty(updateLeaveBalanceDto.Name))
                leaveBalance.Name = updateLeaveBalanceDto.Name;

            if (updateLeaveBalanceDto.Description != null)
                leaveBalance.Description = updateLeaveBalanceDto.Description;

            if (updateLeaveBalanceDto.TotalDays.HasValue)
                leaveBalance.TotalDays = updateLeaveBalanceDto.TotalDays.Value;

            if (updateLeaveBalanceDto.UsedDays.HasValue)
                leaveBalance.UsedDays = updateLeaveBalanceDto.UsedDays.Value;

            // Recalculate AvailableDay
            leaveBalance.AvailableDay = leaveBalance.TotalDays - leaveBalance.UsedDays;

            return await UpdateEntityAsync(leaveBalance, cancellationToken);
        }

        private static LeaveBalanceDto MapToDto(LeaveBalance leaveBalance, User? user)
        {
            return new LeaveBalanceDto
            {
                Id = leaveBalance.Id,
                UserId = leaveBalance.UserId,
                UserName = user?.Name,
                Name = leaveBalance.Name,
                Description = leaveBalance.Description,
                TotalDays = leaveBalance.TotalDays,
                UsedDays = leaveBalance.UsedDays,
                AvailableDay = leaveBalance.AvailableDay,
                CreatedAt = leaveBalance.CreatedAt
            };
        }
    }
}
