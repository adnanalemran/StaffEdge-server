using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.Controllers.Extensions;

namespace ServerSide.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OvertimeController : ControllerBase
    {
        private readonly IOvertimeService _overtimeService;

        public OvertimeController(IOvertimeService overtimeService)
        {
            _overtimeService = overtimeService;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] CreateOvertimeDto dto, CancellationToken cancellationToken)
        {
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var overtime = await _overtimeService.CreateAsync(userId, dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = overtime?.Id }, new { message = "Overtime request created successfully", data = overtime });
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid overtime ID" });
            }

            var overtime = await _overtimeService.GetByIdAsync(id, cancellationToken);
            if (overtime == null) return NotFound(new { message = "Overtime request not found" });

            // Employees can only view their own overtime
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            if (!this.IsAdmin() && userId != overtime.EmployeeId)
            {
                return StatusCode(403, new { message = "Access denied" });
            }

            return Ok(overtime);
        }

        [HttpGet("employee/{employeeId}")]
        [Authorize]
        public async Task<IActionResult> GetByEmployee(int employeeId, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, CancellationToken cancellationToken)
        {
            if (employeeId <= 0)
            {
                return BadRequest(new { message = "Invalid employee ID" });
            }

            // Employees can only view their own overtime
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            if (!this.IsAdmin() && userId != employeeId)
            {
                return StatusCode(403, new { message = "Access denied" });
            }

            var overtimes = await _overtimeService.GetByEmployeeAsync(employeeId, startDate, endDate, cancellationToken);
            return Ok(overtimes);
        }

        [HttpGet("pending")]
        [Authorize]
        public async Task<IActionResult> GetPending(CancellationToken cancellationToken)
        {
            // Only admins can view pending requests
            var adminCheck = this.RequireAdmin();
            if (adminCheck != null) return adminCheck;

            var overtimes = await _overtimeService.GetPendingAsync(cancellationToken);
            return Ok(overtimes);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            // Only admins can view all overtime
            var adminCheck = this.RequireAdmin();
            if (adminCheck != null) return adminCheck;

            var overtimes = await _overtimeService.GetAllAsync(cancellationToken);
            return Ok(overtimes);
        }

        [HttpPost("{id}/approve")]
        [Authorize]
        public async Task<IActionResult> Approve(int id, [FromBody] ApproveOvertimeDto dto, CancellationToken cancellationToken)
        {
            // Only admins can approve
            var adminCheck = this.RequireAdmin();
            if (adminCheck != null) return adminCheck;

            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid overtime ID" });
            }

            if (this.RequireUserId(out int approverId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            var approved = await _overtimeService.ApproveAsync(id, approverId, dto, cancellationToken);
            if (!approved) return NotFound(new { message = "Overtime request not found" });

            var overtime = await _overtimeService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Overtime request approved successfully", data = overtime });
        }

        [HttpPost("{id}/reject")]
        [Authorize]
        public async Task<IActionResult> Reject(int id, [FromBody] string? reason, CancellationToken cancellationToken)
        {
            // Only admins can reject
            var adminCheck = this.RequireAdmin();
            if (adminCheck != null) return adminCheck;

            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid overtime ID" });
            }

            if (this.RequireUserId(out int approverId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            var rejected = await _overtimeService.RejectAsync(id, approverId, reason, cancellationToken);
            if (!rejected) return NotFound(new { message = "Overtime request not found" });

            var overtime = await _overtimeService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Overtime request rejected", data = overtime });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid overtime ID" });
            }

            // Employees can only delete their own pending requests
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            var overtime = await _overtimeService.GetByIdAsync(id, cancellationToken);
            if (overtime == null) return NotFound(new { message = "Overtime request not found" });

            if (!this.IsAdmin() && (userId != overtime.EmployeeId || overtime.Status != 1))
            {
                return StatusCode(403, new { message = "Access denied. You can only delete your own pending requests." });
            }

            var deleted = await _overtimeService.DeleteAsync(id, cancellationToken);
            if (!deleted) return NotFound(new { message = "Overtime request not found" });

            return Ok(new { message = "Overtime request deleted successfully" });
        }
    }
}
