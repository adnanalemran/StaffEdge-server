using ServerSide.DAL.Domain;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.DAL.Interface
{
    public interface IMessageRepository : IRepository<Message>
    {
        Task<IEnumerable<Message>> GetThreadAsync(int userId, int otherUserId, CancellationToken cancellationToken = default);
        Task<Message?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task AddAsync(Message message, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}

