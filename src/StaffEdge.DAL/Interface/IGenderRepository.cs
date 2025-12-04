using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using StaffEdge.DAL.Domain;

namespace StaffEdge.DAL.Interface
{
    public interface IGenderRepository: IRepository<Gender>
    {
        //Task<IEnumerable<Gender>> GetAllAsync(CancellationToken cancellationToken = default);
        //Task<Gender?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        //Task AddAsync(Gender gender, CancellationToken cancellationToken = default);
        Task UpdateAsync(Gender gender, CancellationToken cancellationToken = default);
        //Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}


