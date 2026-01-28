using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;

namespace ServerSide.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkDayController : ControllerBase
    {
        private readonly IWorkDayService _workDayService;

        public WorkDayController(IWorkDayService workdayservice) => _workDayService = workdayservice;

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
            => Ok(await _workDayService.GetAllAsync(cancellationToken));

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var workday = await _workDayService.GetByIdAsync(id, cancellationToken);
            if (workday == null) return NotFound(new { message = "Workday not found" });
            return Ok(workday);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Create([FromBody] CreateWorkDayDto createWorkDayDto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ok = await _workDayService.CreateAsync(createWorkDayDto, cancellationToken);
            if (!ok) return BadRequest(new { message = "Failed to create workday" });
            
            return Ok(new { message = "Workday created successfully", data = createWorkDayDto });
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateWorkDayDto updateWorkDayDto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updated = await _workDayService.UpdateAsync(id, updateWorkDayDto, cancellationToken);
            if (!updated) return BadRequest(new { message = "Update failed. Workday not found." });

            var workday = await _workDayService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Workday updated successfully", data = workday });
        }

        [HttpPut("status/{id}")]
        [Authorize]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken cancellationToken)
        {
            var result = await _workDayService.ToggleStatusAsync(id, cancellationToken);
            if (!result) return NotFound(new { message = "Workday not found" });

            var workday = await _workDayService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Workday status updated successfully", data = workday });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            try
            {
                var ok = await _workDayService.DeleteAsync(id, cancellationToken);
                if (!ok) return NotFound(new { message = "Workday not found" });
                return Ok(new { message = "Workday deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the workday.", detail = ex.Message });
            }
        }
    }
}

