using Microsoft.EntityFrameworkCore;
using ServerSide.DAL.Data;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.DAL.Repository
{
    public class BookmarkRepository : Repository<Bookmark>, IBookmarkRepository
    {
        private readonly AppDbContext _context;

        public BookmarkRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Bookmark>> GetAllAsync(CancellationToken cancellationToken = default)
            => await _context.Bookmarks
                .AsNoTracking()
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync(cancellationToken);

        public async Task<IEnumerable<Bookmark>> GetByUserAsync(int userId, CancellationToken cancellationToken = default)
            => await _context.Bookmarks
                .AsNoTracking()
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync(cancellationToken);

        public async Task<Bookmark?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
            => await _context.Bookmarks.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

        public async Task AddAsync(Bookmark bookmark, CancellationToken cancellationToken = default)
            => await _context.Bookmarks.AddAsync(bookmark, cancellationToken);

        public async Task UpdateAsync(Bookmark bookmark, CancellationToken cancellationToken = default)
        {
            _context.Bookmarks.Update(bookmark);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Bookmarks.FindAsync(new object[] { id }, cancellationToken);
            if (entity != null)
            {
                _context.Bookmarks.Remove(entity);
            }
        }
    }
}
