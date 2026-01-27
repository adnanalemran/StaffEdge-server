using ServerSide.BLL.DTO;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Interface
{
    public interface IAIAnalysisService
    {
        Task<AIAnalysisDto> GetCompleteAnalysisAsync(int userId, int userRole, CancellationToken cancellationToken = default);
        Task<AIAnalysisDto> GetAnalysisByCategoryAsync(string category, int userId, int userRole, CancellationToken cancellationToken = default);
    }
}
