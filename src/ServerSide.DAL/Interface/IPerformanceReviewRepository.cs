using ServerSide.DAL.Domain;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.DAL.Interface
{
    public interface IPerformanceReviewRepository : IRepository<PerformanceReview>
    {
        Task<List<PerformanceReview>> GetByEmployeeAsync(int employeeId, CancellationToken cancellationToken = default);
        Task<List<PerformanceReview>> GetByReviewerAsync(int reviewerId, CancellationToken cancellationToken = default);
    }
}
