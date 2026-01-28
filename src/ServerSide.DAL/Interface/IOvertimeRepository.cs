using ServerSide.DAL.Domain;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.DAL.Interface
{
    public interface IOvertimeRepository : IRepository<Overtime>
    {
        Task<List<Overtime>> GetByEmployeeAsync(int employeeId, DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default);
        Task<List<Overtime>> GetPendingAsync(CancellationToken cancellationToken = default);
    }
}
