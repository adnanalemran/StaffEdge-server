using ServerSide.DAL.Domain;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.DAL.Interface
{
    public interface IWorkSheetRepository : IRepository<WorkSheet>
    {
        Task<List<WorkSheet>> GetByEmployeeAsync(int employeeId, DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default);
        Task<List<WorkSheet>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(int employeeId, DateTime date, string task, CancellationToken cancellationToken = default);
    }
}
