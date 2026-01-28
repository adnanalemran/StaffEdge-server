using ServerSide.DAL.Domain;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.DAL.Interface
{
    public interface INotificationRepository : IRepository<Notification>
    {
        Task<List<Notification>> GetByUserAsync(int userId, bool? isRead = null, CancellationToken cancellationToken = default);
        Task<int> GetUnreadCountAsync(int userId, CancellationToken cancellationToken = default);
    }
}
