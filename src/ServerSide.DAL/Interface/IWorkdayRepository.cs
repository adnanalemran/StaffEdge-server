using ServerSide.DAL.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerSide.DAL.Interface
{
    /// <summary>
    /// Repository contract for working with <see cref="WorkDay"/> entities.
    /// </summary>
    public interface IWorkdayRepository : IRepository<WorkDay>
    {
        Task<IEnumerable<WorkDay>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<WorkDay?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task AddAsync(WorkDay workDay, CancellationToken cancellationToken = default);
        Task UpdateAsync(WorkDay workDay, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}

