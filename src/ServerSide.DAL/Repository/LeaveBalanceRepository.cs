using Microsoft.EntityFrameworkCore;
using ServerSide.DAL.Data;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.DAL.Repository
{
    public class LeaveBalanceRepository : Repository<LeaveBalance>, ILeaveBalanceRepository
    {
        private readonly AppDbContext _context;

        public LeaveBalanceRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task AddAsync(LeaveBalance leaveBalance, CancellationToken cancellationToken = default)
            => await _context.Set<LeaveBalance>().AddAsync(leaveBalance, cancellationToken);

        public async Task RemoveAsync(LeaveBalance leaveBalance, CancellationToken cancellationToken = default)
        {
            _context.Set<LeaveBalance>().Remove(leaveBalance);
        }
    }
}
