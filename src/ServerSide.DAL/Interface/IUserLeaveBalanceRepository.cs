using ServerSide.DAL.Domain;
using System.Threading.Tasks;

namespace ServerSide.DAL.Interface
{
    public interface IUserLeaveBalanceRepository : IRepository<UserLeaveBalance>
    {
        Task<UserLeaveBalance?> GetByUserAndLeaveBalanceAsync(int userId, int leaveBalanceId, System.Threading.CancellationToken cancellationToken = default);
        Task<System.Collections.Generic.IEnumerable<UserLeaveBalance>> GetByUserIdAsync(int userId, System.Threading.CancellationToken cancellationToken = default);
    }
}
