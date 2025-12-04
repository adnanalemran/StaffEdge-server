using StaffEdge.DAL.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaffEdge.DAL.Interface
{
    public interface IHolidayRepository : IRepository<Holiday>
    {
        //Task<IEnumerable<Holiday>> GetAllAsync(CancellationToken cancellationToken = default);
        //Task<Holiday?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        //Task AddAsync(Holiday holyday, CancellationToken cancellationToken = default);
        Task UpdateAsync(Holiday holyday, CancellationToken cancellationToken = default);
        //Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
