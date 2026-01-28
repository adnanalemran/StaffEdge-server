using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System.Security.Claims;

namespace ServerSide.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveService _leaveService;
        private readonly IUserRepository _userRepository;

        public LeaveController(ILeaveService leaveService, IUserRepository userRepository)
        {
            _leaveService = leaveService;
            _userRepository = userRepository;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            // Get user ID and role from JWT token
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int? userId = null;
            if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out int parsedUserId))
            {
                userId = parsedUserId;
            }

            // Try multiple claim types for role
            var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(roleClaim))
            {
                // Try alternative claim names
                roleClaim = User.FindFirst("role")?.Value ?? User.FindFirst("Role")?.Value;
            }
            
            int? userRole = null;
            if (!string.IsNullOrEmpty(roleClaim) && int.TryParse(roleClaim, out int parsedRole))
            {
                userRole = parsedRole;
            }
            else if (userId.HasValue)
            {
                // If role is not in token, fetch from database for security
                var user = await _userRepository.GetByIdAsync(userId.Value, cancellationToken);
                if (user != null)
                {
                    userRole = (int)user.UserRole;
                }
            }

            return Ok(await _leaveService.GetAllAsync(userId, userRole, cancellationToken));
        }

        /// <summary>
        /// Get leave balances for a specific user
        /// </summary>
        [HttpGet("balance")]
        [Authorize]
        public async Task<IActionResult> GetMyLeaveBalances([FromQuery(Name = "userId")] int userId, CancellationToken cancellationToken)
        {
            if (userId <= 0)
            {
                return BadRequest(new { message = "Invalid userId. userId must be greater than 0." });
            }

            var balances = await _leaveService.GetUserLeaveBalancesAsync(userId, cancellationToken);
            
            // Ensure we only return balances that match the userId
            var filteredBalances = balances?.Where(b => b.UserId == userId).ToList() ?? new List<UserLeaveBalanceDto>();
            
            return Ok(new 
            { 
                userId = userId,
                balances = filteredBalances
            });
        }

        /// <summary>
        /// Apply for leave - Employee endpoint
        /// </summary>
        [HttpPost("apply")]
        [Authorize]
        public async Task<IActionResult> ApplyLeave([FromBody] ApplyLeaveDto applyLeaveDto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Get user ID from JWT token
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            var (success, leave, errorMessage) = await _leaveService.ApplyLeaveAsync(userId, applyLeaveDto, cancellationToken);

            if (!success)
            {
                return BadRequest(new { message = errorMessage ?? "Failed to submit leave application" });
            }

            return CreatedAtAction(nameof(GetById), new { id = leave!.Id }, new { message = "Leave application submitted successfully", data = leave });
        }

        /// <summary>
        /// Approve leave - Admin endpoint
        /// </summary>
        [HttpPost("{id}/approve")]
        [Authorize]
        public async Task<IActionResult> ApproveLeave(int id, [FromBody] ApproveLeaveDto? approveLeaveDto, CancellationToken cancellationToken)
        {
            // Get approver ID and role from JWT token
            var approverIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(approverIdClaim) || !int.TryParse(approverIdClaim, out int approverId))
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            // Check if user is Admin
            var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(roleClaim) || !int.TryParse(roleClaim, out int userRole) || userRole != (int)Role.Admin)
            {
                return StatusCode(403, new { message = "Only administrators can approve leave requests" });
            }

            var (success, errorMessage) = await _leaveService.ApproveLeaveAsync(id, approverId, approveLeaveDto, cancellationToken);

            if (!success)
            {
                return BadRequest(new { message = errorMessage ?? "Failed to approve leave" });
            }

            var leave = await _leaveService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Leave approved successfully", data = leave });
        }

        /// <summary>
        /// Reject leave - Admin endpoint
        /// </summary>
        [HttpPost("{id}/reject")]
        [Authorize]
        public async Task<IActionResult> RejectLeave(int id, [FromBody] RejectLeaveDto rejectLeaveDto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Get approver ID and role from JWT token
            var approverIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(approverIdClaim) || !int.TryParse(approverIdClaim, out int approverId))
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            // Check if user is Admin
            var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(roleClaim) || !int.TryParse(roleClaim, out int userRole) || userRole != (int)Role.Admin)
            {
                return StatusCode(403, new { message = "Only administrators can reject leave requests" });
            }

            var (success, errorMessage) = await _leaveService.RejectLeaveAsync(id, approverId, rejectLeaveDto, cancellationToken);

            if (!success)
            {
                return BadRequest(new { message = errorMessage ?? "Failed to reject leave" });
            }

            var leave = await _leaveService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Leave rejected successfully", data = leave });
        }

        /// <summary>
        /// Cancel leave - Employee endpoint (only for own pending leaves) - Deletes the leave request
        /// </summary>
        [HttpPost("{id}/cancel")]
        [Authorize]
        public async Task<IActionResult> CancelLeave(int id, CancellationToken cancellationToken)
        {
            // Get user ID from JWT token
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            var (success, errorMessage) = await _leaveService.CancelLeaveAsync(id, userId, cancellationToken);

            if (!success)
            {
                return BadRequest(new { message = errorMessage ?? "Failed to cancel leave request" });
            }

            return Ok(new { message = "Leave request cancelled and deleted successfully" });
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var leave = await _leaveService.GetByIdAsync(id, cancellationToken);
            if (leave == null) return NotFound(new { message = "Leave not found" });
            return Ok(leave);
        }

        /// <summary>
        /// Allocate leave balance to a user - Admin endpoint
        /// </summary>
        [HttpPost("balance/allocate")]
        [Authorize]
        public async Task<IActionResult> AllocateLeaveBalance([FromBody] AllocateLeaveBalanceDto allocateDto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var (success, balance, errorMessage) = await _leaveService.AllocateLeaveBalanceAsync(allocateDto, cancellationToken);

            if (!success)
            {
                return BadRequest(new { message = errorMessage ?? "Failed to allocate leave balance" });
            }

            return Ok(new { message = "Leave balance allocated successfully", data = balance });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            try
            {
                var deleted = await _leaveService.DeleteAsync(id, cancellationToken);
                if (!deleted) return BadRequest(new { message = $"Cannot delete leave. Leave not found or already processed." });
                return Ok(new { message = "Leave deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the leave.", error = ex.Message });
            }
        }
    }
}
