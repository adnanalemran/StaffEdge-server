using ServerSide.BLL.DTO;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Interface
{
    public interface IMessageService
    {
        Task<IEnumerable<MessageDto>> GetThreadAsync(int userId, int otherUserId, CancellationToken cancellationToken = default);
        Task<MessageDto> SendAsync(int senderId, CreateMessageDto dto, CancellationToken cancellationToken = default);
        Task<MessageDto?> UpdateAsync(int id, int userId, UpdateMessageDto dto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, int userId, CancellationToken cancellationToken = default);
    }
}

