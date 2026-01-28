using Microsoft.EntityFrameworkCore;
using ServerSide.DAL.Data;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.DAL.Repository
{
    public class AnnouncementRepository : Repository<Announcement>, IAnnouncementRepository
    {
        private readonly AppDbContext _context;

        public AnnouncementRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Announcement>> GetAllAsync(CancellationToken cancellationToken = default)
            => await _context.Announcements
                .AsNoTracking()
                .ToListAsync(cancellationToken);

        public async Task<Announcement?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
            => await _context.Announcements
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        public async Task AddAsync(Announcement announcement, CancellationToken cancellationToken = default)
            => await _context.Announcements.AddAsync(announcement, cancellationToken);

        public async Task UpdateAsync(Announcement announcement, CancellationToken cancellationToken = default)
        {
            _context.Announcements.Update(announcement);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Announcements.FindAsync(new object[] { id }, cancellationToken);
            if (entity != null)
            {
                _context.Announcements.Remove(entity);
            }
        }
    }
}

