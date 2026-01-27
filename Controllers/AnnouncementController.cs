using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;

namespace ServerSide.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnnouncementController : ControllerBase
    {
        private readonly IAnnouncementService _announcementService;

        public AnnouncementController(IAnnouncementService announcementService)
        {
            _announcementService = announcementService;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var announcements = await _announcementService.GetAllAsync(cancellationToken);
            return Ok(announcements);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var announcement = await _announcementService.GetByIdAsync(id, cancellationToken);
            if (announcement == null) return NotFound();
            return Ok(announcement);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] AnnouncementDto announcementDto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ok = await _announcementService.CreateAsync(announcementDto, cancellationToken);
            if (!ok) return BadRequest(new { message = "Failed to create announcement" });
            return Ok(announcementDto);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] AnnouncementDto announcementDto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updated = await _announcementService.UpdateAsync(id, announcementDto, cancellationToken);
            if (!updated) return BadRequest(new { message = "Update failed" });

            var announcement = await _announcementService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Announcement updated successfully", data = announcement });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var ok = await _announcementService.DeleteAsync(id, cancellationToken);
            if (!ok) return NotFound(new { message = "Announcement not found" });
            return Ok(new { message = "Announcement deleted successfully" });
        }

        [HttpPut("status/{id}")]
        [Authorize]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken cancellationToken)
        {
            var result = await _announcementService.ToggleStatusAsync(id, cancellationToken);
            if (!result) return NotFound(new { message = "Announcement not found" });

            var announcement = await _announcementService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Announcement status updated successfully", data = announcement });
        }
    }
}

