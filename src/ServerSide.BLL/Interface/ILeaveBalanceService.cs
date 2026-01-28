using ServerSide.BLL.DTO;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Interface
{
    public interface ILeaveBalanceService
    {
        Task<IEnumerable<LeaveBalanceDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<LeaveBalanceDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<LeaveBalanceDto?> CreateAsync(CreateLeaveBalanceDto createLeaveBalanceDto, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(int id, UpdateLeaveBalanceDto updateLeaveBalanceDto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
