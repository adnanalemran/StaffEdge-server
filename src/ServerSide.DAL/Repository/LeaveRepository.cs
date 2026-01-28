using ServerSide.DAL.Data;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServerSide.DAL.Repository
{
    public class LeaveRepository : Repository<Leave>, ILeaveRepository
    {
        private readonly AppDbContext _context;
        public LeaveRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task AddAsync(Leave leave, CancellationToken cancellationToken = default)
            => await _context.Set<Leave>().AddAsync(leave, cancellationToken);

        public async Task RemoveAsync(Leave leave, CancellationToken cancellationToken = default)
        {
            _context.Set<Leave>().Remove(leave);
            await Task.CompletedTask;
        }
    }
}
