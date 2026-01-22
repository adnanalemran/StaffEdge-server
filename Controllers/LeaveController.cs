using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using System.Security.Claims;

namespace ServerSide.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveService _leaveService;

        public LeaveController(ILeaveService leaveService) => _leaveService = leaveService;

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
            => Ok(await _leaveService.GetAllAsync(cancellationToken));

        /// <summary>
        /// Get leave balances for a specific user
        /// </summary>
        [HttpGet("balance")]
        [Authorize]
        public async Task<IActionResult> GetMyLeaveBalances([FromQuery] int userId, CancellationToken cancellationToken)
        {
            if (userId <= 0)
            {
                return BadRequest(new { message = "Invalid userId. userId must be greater than 0." });
            }

            var balances = await _leaveService.GetUserLeaveBalancesAsync(userId, cancellationToken);
            var balancesList = balances?.ToList() ?? new List<UserLeaveBalanceDto>();
            
            if (!balancesList.Any())
            {
                return Ok(new 
                { 
                    userId = userId,
                    balances = balancesList,
                    message = "No leave balances allocated for this user. Please contact administrator to allocate leave days."
                });
            }
            
            return Ok(new 
            { 
                userId = userId,
                balances = balancesList
            });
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
            // Get approver ID from JWT token
            var approverIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(approverIdClaim) || !int.TryParse(approverIdClaim, out int approverId))
            {
                return Unauthorized(new { message = "Invalid user token" });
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

            // Get approver ID from JWT token
            var approverIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(approverIdClaim) || !int.TryParse(approverIdClaim, out int approverId))
            {
                return Unauthorized(new { message = "Invalid user token" });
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
