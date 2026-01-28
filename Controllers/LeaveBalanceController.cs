using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.Interface;
using ServerSide.BLL.DTO;

namespace ServerSide.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveBalanceController : ControllerBase
    {
        private readonly ILeaveBalanceService _leaveBalanceService;

        public LeaveBalanceController(ILeaveBalanceService leaveBalanceService) => _leaveBalanceService = leaveBalanceService;

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
            => Ok(await _leaveBalanceService.GetAllAsync(cancellationToken));

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var leaveBalance = await _leaveBalanceService.GetByIdAsync(id, cancellationToken);
            if (leaveBalance == null) return NotFound(new { message = "Leave balance not found" });
            return Ok(leaveBalance);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] CreateLeaveBalanceDto createLeaveBalanceDto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var created = await _leaveBalanceService.CreateAsync(createLeaveBalanceDto, cancellationToken);
                if (created == null)
                {
                    return BadRequest(new { message = $"Failed to create leave balance. User with ID {createLeaveBalanceDto.UserId} not found." });
                }

                return CreatedAtAction(nameof(GetById), new { id = created.Id }, new { message = "Leave balance created successfully", data = created });
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(500, new 
                { 
                    message = "Database error while creating leave balance.", 
                    error = ex.Message 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new 
                { 
                    message = "An error occurred while creating the leave balance.", 
                    error = ex.Message 
                });
            }
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateLeaveBalanceDto updateLeaveBalanceDto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var updated = await _leaveBalanceService.UpdateAsync(id, updateLeaveBalanceDto, cancellationToken);
                if (!updated) return BadRequest(new { message = "Failed to update leave balance. Leave balance or user not found." });

                var leaveBalance = await _leaveBalanceService.GetByIdAsync(id, cancellationToken);
                return Ok(new { message = "Leave balance updated successfully", data = leaveBalance });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the leave balance.", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            try
            {
                var deleted = await _leaveBalanceService.DeleteAsync(id, cancellationToken);
                if (!deleted) return NotFound(new { message = $"Leave balance with ID {id} not found" });
                return Ok(new { message = "Leave balance deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the leave balance.", error = ex.Message });
            }
        }
    }
}
