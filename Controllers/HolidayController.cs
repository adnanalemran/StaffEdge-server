using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.Controllers.Extensions;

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
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid holiday ID" });
            }

            var holiday = await _holidayService.GetByIdAsync(id, cancellationToken);
            if (holiday == null) return NotFound(new { message = "Holiday not found" });
            return Ok(holiday);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] HolidayDto holidayDto, CancellationToken cancellationToken)
        {
            // Only admins can create holidays
            var adminCheck = this.RequireAdmin();
            if (adminCheck != null) return adminCheck;

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ok = await _holidayService.CreateAsync(holidayDto, cancellationToken);
            if (!ok) return BadRequest(new { message = "Failed to create holiday" });
            
            return CreatedAtAction(nameof(GetById), new { id = holidayDto.Id }, new { message = "Holiday created successfully", data = holidayDto });
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] HolidayDto holidayDto, CancellationToken cancellationToken)
        {
            // Only admins can update holidays
            var adminCheck = this.RequireAdmin();
            if (adminCheck != null) return adminCheck;

            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid holiday ID" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updated = await _holidayService.UpdateAsync(id, holidayDto, cancellationToken);
            if (!updated) return BadRequest(new { message = "Update failed. Holiday not found." });

            var holiday = await _holidayService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Holiday updated successfully", data = holiday });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            // Only admins can delete holidays
            var adminCheck = this.RequireAdmin();
            if (adminCheck != null) return adminCheck;

            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid holiday ID" });
            }

            try
            {
                var ok = await _holidayService.DeleteAsync(id, cancellationToken);
                if (!ok) return NotFound(new { message = "Holiday not found" });
                return Ok(new { message = "Holiday deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the holiday.", detail = ex.Message });
            }
        }

        [HttpPut("status/{id}")]
        [Authorize]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken cancellationToken)
        {
            // Only admins can toggle holiday status
            var adminCheck = this.RequireAdmin();
            if (adminCheck != null) return adminCheck;

            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid holiday ID" });
            }

            var result = await _holidayService.ToggleStatusAsync(id, cancellationToken);
            if (!result) return NotFound(new { message = "Holiday not found" });

            var holiday = await _holidayService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Holiday status updated successfully", data = holiday });
        }
    }
}

