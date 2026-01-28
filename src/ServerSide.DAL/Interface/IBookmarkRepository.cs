using ServerSide.DAL.Domain;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.DAL.Interface
{
    public interface IBookmarkRepository : IRepository<Bookmark>
    {
        Task<IEnumerable<Bookmark>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<Bookmark>> GetByUserAsync(int userId, CancellationToken cancellationToken = default);
        Task<Bookmark?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task AddAsync(Bookmark bookmark, CancellationToken cancellationToken = default);
        Task UpdateAsync(Bookmark bookmark, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
