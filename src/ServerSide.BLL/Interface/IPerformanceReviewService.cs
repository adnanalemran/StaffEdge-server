using ServerSide.BLL.DTO;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Interface
{
    public interface IPerformanceReviewService
    {
        Task<PerformanceReviewDto?> CreateAsync(CreatePerformanceReviewDto dto, int reviewerId, CancellationToken cancellationToken = default);
        Task<PerformanceReviewDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<List<PerformanceReviewDto>> GetByEmployeeAsync(int employeeId, CancellationToken cancellationToken = default);
        Task<List<PerformanceReviewDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(int id, CreatePerformanceReviewDto dto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> AcknowledgeAsync(int id, int employeeId, CancellationToken cancellationToken = default);
    }
}
