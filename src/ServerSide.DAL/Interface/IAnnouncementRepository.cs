using ServerSide.DAL.Domain;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace ServerSide.DAL.Interface
{
    public interface IAnnouncementRepository : IRepository<Announcement>
    {
        Task<IEnumerable<Announcement>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Announcement?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task AddAsync(Announcement announcement, CancellationToken cancellationToken = default);
        Task UpdateAsync(Announcement announcement, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}

