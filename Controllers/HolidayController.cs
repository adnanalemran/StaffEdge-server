using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StaffEdge.BLL.DTO;
using StaffEdge.BLL.Interface;
using StaffEdge.BLL.Services;

namespace StaffEdge.Controllers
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
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var holidays = await _holidayService.GetAllAsync(cancellationToken);
            return Ok(holidays);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var holiday = await _holidayService.GetByIdAsync(id, cancellationToken);
            if (holiday == null) return NotFound();
            return Ok(holiday);
        }
        [HttpPost]
        public async Task<IActionResult> Create(HolidayDto holidayDto, CancellationToken cancellationToken)
        {
            var ok = await _holidayService.CreateAsync(holidayDto, cancellationToken);
            if (!ok) return BadRequest();
            return Ok(holidayDto);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var ok = await _holidayService.DeleteAsync(id, cancellationToken);
            if (!ok) return BadRequest();
            return Ok();
        }
        [HttpGet]
        [Route("toggle/{id}")]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken cancellationToken)
        {
            var result = await _holidayService.ToggleStatusAsync(id, cancellationToken);
            if (!result) return BadRequest();
            return Ok(new { message = "Update !" });
        }
        [HttpPost]
        [Route("update/{id}")]
        public async Task<IActionResult> Update(int id, HolidayDto holidayDto, CancellationToken cancellationToken)
        {
            var ok = await _holidayService.UpdateAsync(id, holidayDto, cancellationToken);
            if (!ok) return BadRequest();
            return Ok();
        }

    }
}
