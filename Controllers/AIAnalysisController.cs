using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.Interface;
using ServerSide.Controllers.Extensions;

namespace ServerSide.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AIAnalysisController : ControllerBase
    {
        private readonly IAIAnalysisService _aiAnalysisService;

        public AIAnalysisController(IAIAnalysisService aiAnalysisService)
        {
            _aiAnalysisService = aiAnalysisService;
        }

        [HttpGet("complete")]
        public async Task<IActionResult> GetCompleteAnalysis(CancellationToken cancellationToken)
        {
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            var role = this.GetUserRole();
            int userRole = (int)(role ?? ServerSide.DAL.Domain.Role.Employee);

            var analysis = await _aiAnalysisService.GetCompleteAnalysisAsync(userId, userRole, cancellationToken);
            return Ok(analysis);
        }

        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetAnalysisByCategory(string category, CancellationToken cancellationToken)
        {
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            var role = this.GetUserRole();
            int userRole = (int)(role ?? ServerSide.DAL.Domain.Role.Employee);

            var analysis = await _aiAnalysisService.GetAnalysisByCategoryAsync(category, userId, userRole, cancellationToken);
            return Ok(analysis);
        }
    }
}
