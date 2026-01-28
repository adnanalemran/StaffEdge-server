using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;

namespace ServerSide.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // GET: api/Tasks/user/5
        [HttpGet("user/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetByUser(int userId, CancellationToken cancellationToken)
        {
            if (userId <= 0)
            {
                return BadRequest(new { message = "Invalid user ID" });
            }

            var tasks = await _taskService.GetByUserAsync(userId, cancellationToken);
            return Ok(tasks);
        }

        // POST: api/Tasks
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] TaskDto taskDto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ok = await _taskService.CreateAsync(taskDto, cancellationToken);
            if (!ok) return BadRequest(new { message = "Failed to create task" });
            return Ok(taskDto);
        }

        // PUT: api/Tasks/5
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] TaskDto taskDto, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid task ID" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updated = await _taskService.UpdateAsync(id, taskDto, cancellationToken);
            if (!updated) return BadRequest(new { message = "Update failed. Task not found." });

            var task = await _taskService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Task updated successfully", data = task });
        }

        // DELETE: api/Tasks/5
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid task ID" });
            }

            try
            {
                var ok = await _taskService.DeleteAsync(id, cancellationToken);
                if (!ok) return NotFound(new { message = "Task not found" });
                return Ok(new { message = "Task deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the task.", detail = ex.Message });
            }
        }
    }
}

