using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.Controllers.Extensions;

namespace ServerSide.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;

        public AttendanceController(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        [HttpPost("clock-in")]
        [Authorize]
        public async Task<IActionResult> ClockIn([FromBody] ClockInDto clockInDto, CancellationToken cancellationToken)
        {
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var attendance = await _attendanceService.ClockInAsync(userId, clockInDto, cancellationToken);
            if (attendance == null)
            {
                return BadRequest(new { message = "You have already clocked in today" });
            }

            return Ok(new { message = "Clocked in successfully", data = attendance });
        }

        [HttpPost("clock-out")]
        [Authorize]
        public async Task<IActionResult> ClockOut([FromBody] ClockOutDto clockOutDto, CancellationToken cancellationToken)
        {
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var attendance = await _attendanceService.ClockOutAsync(userId, clockOutDto, cancellationToken);
            if (attendance == null)
            {
                return BadRequest(new { message = "No active clock-in found. Please clock in first." });
            }

            return Ok(new { message = "Clocked out successfully", data = attendance });
        }

        [HttpGet("today")]
        [Authorize]
        public async Task<IActionResult> GetTodayAttendance(CancellationToken cancellationToken)
        {
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            var attendance = await _attendanceService.GetTodayAttendanceAsync(userId, cancellationToken);
            if (attendance == null)
            {
                return Ok(new { message = "No attendance record for today" });
            }
            return Ok(attendance);
        }

        [HttpGet("employee/{employeeId}")]
        [Authorize]
        public async Task<IActionResult> GetByEmployee(int employeeId, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, CancellationToken cancellationToken)
        {
            if (employeeId <= 0)
            {
                return BadRequest(new { message = "Invalid employee ID" });
            }

            // Employees can only view their own attendance
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            if (!this.IsAdmin() && userId != employeeId)
            {
                return StatusCode(403, new { message = "Access denied. You can only view your own attendance." });
            }

            var attendances = await _attendanceService.GetByEmployeeAsync(employeeId, startDate, endDate, cancellationToken);
            return Ok(attendances);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, CancellationToken cancellationToken)
        {
            // Only admins can view all attendance
            var adminCheck = this.RequireAdmin();
            if (adminCheck != null) return adminCheck;

            var attendances = await _attendanceService.GetAllAsync(startDate, endDate, cancellationToken);
            return Ok(attendances);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid attendance ID" });
            }

            var attendance = await _attendanceService.GetByIdAsync(id, cancellationToken);
            if (attendance == null)
            {
                return NotFound(new { message = "Attendance record not found" });
            }

            // Employees can only view their own attendance
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            if (!this.IsAdmin() && userId != attendance.EmployeeId)
            {
                return StatusCode(403, new { message = "Access denied" });
            }

            return Ok(attendance);
        }
    }
}
