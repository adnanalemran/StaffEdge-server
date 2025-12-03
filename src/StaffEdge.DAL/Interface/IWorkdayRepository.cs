using StaffEdge.DAL.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaffEdge.DAL.Interface
{
    public interface IWorkdayRepository
    {
        Task<IEnumerable<WorkDay>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<WorkDay?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task AddAsync(WorkDay gender, CancellationToken cancellationToken = default);
        Task UpdateAsync(WorkDay gender, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> CreateAsync(WorkDay workdayDto, CancellationToken cancellationToken = default);
    }
}
