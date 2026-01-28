using ServerSide.BLL.DTO;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Interface
{
    public interface IOvertimeService
    {
        Task<OvertimeDto?> CreateAsync(int employeeId, CreateOvertimeDto dto, CancellationToken cancellationToken = default);
        Task<OvertimeDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<List<OvertimeDto>> GetByEmployeeAsync(int employeeId, System.DateTime? startDate = null, System.DateTime? endDate = null, CancellationToken cancellationToken = default);
        Task<List<OvertimeDto>> GetPendingAsync(CancellationToken cancellationToken = default);
        Task<List<OvertimeDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<bool> ApproveAsync(int id, int approverId, ApproveOvertimeDto dto, CancellationToken cancellationToken = default);
        Task<bool> RejectAsync(int id, int approverId, string? reason, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
