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
            if (workday == null) return NotFound();
            return Ok(workday);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(CreateGenderDto createGenderDto, CancellationToken cancellationToken)
        {
            var ok = await _workDayService.CreateAsync(createGenderDto, cancellationToken);
            if (!ok) return BadRequest();
            return Ok(createGenderDto);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, UpdateGenderDto updateGenderDto, CancellationToken cancellationToken)
        {
            var updated = await _workDayService.UpdateAsync(id, updateGenderDto, cancellationToken);
            if (!updated) return BadRequest(new { message = "Update failed" });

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
            var ok = await _workDayService.DeleteAsync(id, cancellationToken);
            if (!ok) return NotFound(new { message = "Workday not found" });
            return Ok(new { message = "Workday deleted successfully" });
        }
    }
}

