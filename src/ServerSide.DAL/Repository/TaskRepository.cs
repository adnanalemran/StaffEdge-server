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
    public class TaskRepository : Repository<TaskItem>, ITaskRepository
    {
        private readonly AppDbContext _context;

        public TaskRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskItem>> GetByUserAsync(int userId, CancellationToken cancellationToken = default)
            => await _context.Tasks
                .AsNoTracking()
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync(cancellationToken);

        public async Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
            => await _context.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        public async Task AddAsync(TaskItem task, CancellationToken cancellationToken = default)
            => await _context.Tasks.AddAsync(task, cancellationToken);

        public async Task UpdateAsync(TaskItem task, CancellationToken cancellationToken = default)
        {
            _context.Tasks.Update(task);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Tasks.FindAsync(new object[] { id }, cancellationToken);
            if (entity != null)
            {
                _context.Tasks.Remove(entity);
            }
        }
    }
}

