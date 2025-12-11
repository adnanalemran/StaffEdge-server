using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.BLL.Services;

namespace ServerSide.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HolidayController : ControllerBase
    {
        private readonly IHolydayService _holidayService;
        public HolidayController(IHolydayService holidayService)
        {
            _holidayService = holidayService;
        }


        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var holidays = await _holidayService.GetAllAsync(cancellationToken);
            return Ok(holidays);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var holiday = await _holidayService.GetByIdAsync(id, cancellationToken);
            if (holiday == null) return NotFound();
            return Ok(holiday);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(HolidayDto holidayDto, CancellationToken cancellationToken)
        {
            var ok = await _holidayService.CreateAsync(holidayDto, cancellationToken);
            if (!ok) return BadRequest();
            return Ok(holidayDto);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, HolidayDto holidayDto, CancellationToken cancellationToken)
        {
            var updated = await _holidayService.UpdateAsync(id, holidayDto, cancellationToken);
            if (!updated) return BadRequest(new { message = "Update failed" });

            var holiday = await _holidayService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Holiday updated successfully", data = holiday });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var ok = await _holidayService.DeleteAsync(id, cancellationToken);
            if (!ok) return NotFound(new { message = "Holiday not found" });
            return Ok(new { message = "Holiday deleted successfully" });
        }

        [HttpPut("status/{id}")]
        [Authorize]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken cancellationToken)
        {
            var result = await _holidayService.ToggleStatusAsync(id, cancellationToken);
            if (!result) return NotFound(new { message = "Holiday not found" });

            var holiday = await _holidayService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Holiday status updated successfully", data = holiday });
        }
    }
}

