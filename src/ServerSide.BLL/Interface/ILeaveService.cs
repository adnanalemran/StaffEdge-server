using ServerSide.BLL.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace ServerSide.BLL.Interface
{
    public interface ILeaveService
    {
        Task<IEnumerable<LeaveDto>> GetAllAsync(int? userId = null, int? userRole = null, CancellationToken cancellationToken = default);
        Task<LeaveDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<(bool Success, LeaveDto? Leave, string? ErrorMessage)> ApplyLeaveAsync(int userId, ApplyLeaveDto applyLeaveDto, CancellationToken cancellationToken = default);
        Task<(bool Success, string? ErrorMessage)> ApproveLeaveAsync(int leaveId, int approverId, ApproveLeaveDto? approveLeaveDto = null, CancellationToken cancellationToken = default);
        Task<(bool Success, string? ErrorMessage)> RejectLeaveAsync(int leaveId, int approverId, RejectLeaveDto rejectLeaveDto, CancellationToken cancellationToken = default);
        Task<(bool Success, string? ErrorMessage)> CancelLeaveAsync(int leaveId, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<UserLeaveBalanceDto>> GetUserLeaveBalancesAsync(int userId, CancellationToken cancellationToken = default);
        Task<UserLeaveBalanceResponseDto> GetUserLeaveBalancesWithTypesAsync(int userId, CancellationToken cancellationToken = default);
        Task<(bool Success, UserLeaveBalanceDto? Balance, string? ErrorMessage)> AllocateLeaveBalanceAsync(AllocateLeaveBalanceDto allocateDto, CancellationToken cancellationToken = default);
        Task<LeaveDto?> CreateAsync(LeaveDto createLeaveDto, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(int id, LeaveDto updateLeaveDto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
