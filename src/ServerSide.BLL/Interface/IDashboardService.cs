using ServerSide.BLL.DTO;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Interface
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetDashboardDataAsync(int userId, int userRole, CancellationToken cancellationToken = default);
    }
}
