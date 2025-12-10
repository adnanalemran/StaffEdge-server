using Microsoft.EntityFrameworkCore;
using ServerSide.DAL.Data;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerSide.DAL.Repository
{
    public class WorkdayRepository : Repository<WorkDay>, IWorkdayRepository
    {
        private readonly AppDbContext _context;
        public WorkdayRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<WorkDay>> GetAllAsync(CancellationToken cancellationToken = default)
            => await _context.Set<WorkDay>()
                             .AsNoTracking()
                             .OrderBy(w => w.Name)
                             .ToListAsync(cancellationToken);

        public async Task<WorkDay?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
            => await _context.Set<WorkDay>()
                             .AsNoTracking()
                             .SingleOrDefaultAsync(w => w.Id == id, cancellationToken);

        public async Task AddAsync(WorkDay workDay, CancellationToken cancellationToken = default)
            => await _context.Set<WorkDay>().AddAsync(workDay, cancellationToken);

        public async Task UpdateAsync(WorkDay workDay, CancellationToken cancellationToken = default)
        {
            _context.Set<WorkDay>().Update(workDay);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var workDay = await GetByIdAsync(id, cancellationToken);
            if (workDay != null)
            {
                _context.Set<WorkDay>().Remove(workDay);
            }
        }
    }
}

