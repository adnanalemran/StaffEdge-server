using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.Controllers.Extensions;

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
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid announcement ID" });
            }

            var announcement = await _announcementService.GetByIdAsync(id, cancellationToken);
            if (announcement == null) return NotFound(new { message = "Announcement not found" });
            return Ok(announcement);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] AnnouncementDto announcementDto, CancellationToken cancellationToken)
        {
            // Only admins can create announcements
            var adminCheck = this.RequireAdmin();
            if (adminCheck != null) return adminCheck;

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ok = await _announcementService.CreateAsync(announcementDto, cancellationToken);
            if (!ok) return BadRequest(new { message = "Failed to create announcement" });
            
            return CreatedAtAction(nameof(GetById), new { id = announcementDto.Id }, new { message = "Announcement created successfully", data = announcementDto });
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] AnnouncementDto announcementDto, CancellationToken cancellationToken)
        {
            // Only admins can update announcements
            var adminCheck = this.RequireAdmin();
            if (adminCheck != null) return adminCheck;

            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid announcement ID" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updated = await _announcementService.UpdateAsync(id, announcementDto, cancellationToken);
            if (!updated) return BadRequest(new { message = "Update failed. Announcement not found." });

            var announcement = await _announcementService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Announcement updated successfully", data = announcement });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            // Only admins can delete announcements
            var adminCheck = this.RequireAdmin();
            if (adminCheck != null) return adminCheck;

            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid announcement ID" });
            }

            try
            {
                var ok = await _announcementService.DeleteAsync(id, cancellationToken);
                if (!ok) return NotFound(new { message = "Announcement not found" });
                return Ok(new { message = "Announcement deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the announcement.", detail = ex.Message });
            }
        }

        [HttpPut("status/{id}")]
        [Authorize]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken cancellationToken)
        {
            // Only admins can toggle announcement status
            var adminCheck = this.RequireAdmin();
            if (adminCheck != null) return adminCheck;

            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid announcement ID" });
            }

            var result = await _announcementService.ToggleStatusAsync(id, cancellationToken);
            if (!result) return NotFound(new { message = "Announcement not found" });

            var announcement = await _announcementService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Announcement status updated successfully", data = announcement });
        }
    }
}

