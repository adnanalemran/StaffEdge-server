using ServerSide.BLL.DTO;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Interface
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskDto>> GetByUserAsync(int userId, CancellationToken cancellationToken = default);
        Task<TaskDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> CreateAsync(TaskDto taskDto, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(int id, TaskDto taskDto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}

