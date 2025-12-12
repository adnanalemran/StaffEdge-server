using ServerSide.BLL.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServerSide.BLL.Interface
{
    public interface ILeaveService
    {
        Task<IEnumerable<LeaveDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<LeaveDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<LeaveDto?> CreateAsync(LeaveDto createLeaveDto, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(int id, LeaveDto updateLeaveDto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
