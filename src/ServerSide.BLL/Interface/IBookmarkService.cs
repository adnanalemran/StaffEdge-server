using ServerSide.BLL.DTO;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Interface
{
    public interface IBookmarkService
    {
        Task<IEnumerable<BookmarkDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<BookmarkDto>> GetByUserAsync(int userId, CancellationToken cancellationToken = default);
        Task<BookmarkDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> CreateAsync(BookmarkDto bookmarkDto, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(int id, BookmarkDto bookmarkDto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
