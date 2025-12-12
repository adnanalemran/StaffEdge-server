using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;

namespace ServerSide.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveService _leaveService;

        public LeaveController(ILeaveService leaveService) => _leaveService = leaveService;

        [HttpGet]
        //[Authorize]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
            => Ok(await _leaveService.GetAllAsync(cancellationToken));

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var leave = await _leaveService.GetByIdAsync(id, cancellationToken);
            if (leave == null) return NotFound(new { message = "Leave not found" });
            return Ok(leave);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(LeaveDto leaveDto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var created = await _leaveService.CreateAsync(leaveDto, cancellationToken);
                if (created == null)
                {
                    return BadRequest(new { message = $"Failed to create leave. Employee with ID {leaveDto.EmployeeId} not found." });
                }

                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the leave.", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, LeaveDto leaveDto, CancellationToken cancellationToken)
        {
            var updated = await _leaveService.UpdateAsync(id, leaveDto, cancellationToken);
            if (!updated) return BadRequest(new { message = "Failed to update leave. Leave or employee not found." });

            var leave = await _leaveService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Leave updated successfully", data = leave });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            try
            {
                var deleted = await _leaveService.DeleteAsync(id, cancellationToken);
                if (!deleted) return NotFound(new { message = $"Leave with ID {id} not found" });
                return Ok(new { message = "Leave deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the leave.", error = ex.Message });
            }
        }
    }
}
