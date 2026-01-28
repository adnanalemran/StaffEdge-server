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
    public class UserLeaveBalanceRepository : Repository<UserLeaveBalance>, IUserLeaveBalanceRepository
    {
        private readonly AppDbContext _context;

        public UserLeaveBalanceRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<UserLeaveBalance?> GetByUserAndLeaveBalanceAsync(int userId, int leaveBalanceId, CancellationToken cancellationToken = default)
        {
            return await _context.UserLeaveBalances
                .Include(ulb => ulb.User)
                .FirstOrDefaultAsync(ulb => ulb.UserId == userId && ulb.LeaveBalanceId == leaveBalanceId, cancellationToken);
        }

        public async Task<IEnumerable<UserLeaveBalance>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
        {
            return await _context.UserLeaveBalances
                .Include(ulb => ulb.User)
                .Where(ulb => ulb.UserId == userId)
                .ToListAsync(cancellationToken);
        }
    }
}
