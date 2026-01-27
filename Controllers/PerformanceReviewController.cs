using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.Controllers.Extensions;

namespace ServerSide.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PerformanceReviewController : ControllerBase
    {
        private readonly IPerformanceReviewService _reviewService;

        public PerformanceReviewController(IPerformanceReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] CreatePerformanceReviewDto dto, CancellationToken cancellationToken)
        {
            // Only admins can create reviews
            var adminCheck = this.RequireAdmin();
            if (adminCheck != null) return adminCheck;

            if (this.RequireUserId(out int reviewerId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var review = await _reviewService.CreateAsync(dto, reviewerId, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = review?.Id }, new { message = "Performance review created successfully", data = review });
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid review ID" });
            }

            var review = await _reviewService.GetByIdAsync(id, cancellationToken);
            if (review == null) return NotFound(new { message = "Performance review not found" });

            // Employees can only view their own reviews
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            if (!this.IsAdmin() && userId != review.EmployeeId)
            {
                return StatusCode(403, new { message = "Access denied" });
            }

            return Ok(review);
        }

        [HttpGet("employee/{employeeId}")]
        [Authorize]
        public async Task<IActionResult> GetByEmployee(int employeeId, CancellationToken cancellationToken)
        {
            if (employeeId <= 0)
            {
                return BadRequest(new { message = "Invalid employee ID" });
            }

            // Employees can only view their own reviews
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            if (!this.IsAdmin() && userId != employeeId)
            {
                return StatusCode(403, new { message = "Access denied" });
            }

            var reviews = await _reviewService.GetByEmployeeAsync(employeeId, cancellationToken);
            return Ok(reviews);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            // Only admins can view all reviews
            var adminCheck = this.RequireAdmin();
            if (adminCheck != null) return adminCheck;

            var reviews = await _reviewService.GetAllAsync(cancellationToken);
            return Ok(reviews);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] CreatePerformanceReviewDto dto, CancellationToken cancellationToken)
        {
            // Only admins can update reviews
            var adminCheck = this.RequireAdmin();
            if (adminCheck != null) return adminCheck;

            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid review ID" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updated = await _reviewService.UpdateAsync(id, dto, cancellationToken);
            if (!updated) return NotFound(new { message = "Performance review not found" });

            var review = await _reviewService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Performance review updated successfully", data = review });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            // Only admins can delete reviews
            var adminCheck = this.RequireAdmin();
            if (adminCheck != null) return adminCheck;

            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid review ID" });
            }

            var deleted = await _reviewService.DeleteAsync(id, cancellationToken);
            if (!deleted) return NotFound(new { message = "Performance review not found" });

            return Ok(new { message = "Performance review deleted successfully" });
        }

        [HttpPost("{id}/acknowledge")]
        [Authorize]
        public async Task<IActionResult> Acknowledge(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid review ID" });
            }

            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            var acknowledged = await _reviewService.AcknowledgeAsync(id, userId, cancellationToken);
            if (!acknowledged) return NotFound(new { message = "Performance review not found or you don't have permission" });

            return Ok(new { message = "Performance review acknowledged successfully" });
        }
    }
}
