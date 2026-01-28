using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.Controllers.Extensions;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private readonly IMessageService _messageService;

        public MessagesController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        /// <summary>
        /// Get the full message thread between the current user and another user.
        /// </summary>
        [HttpGet("thread/{otherUserId}")]
        [Authorize]
        public async Task<IActionResult> GetThread(int otherUserId, [FromQuery] int page = 1, [FromQuery] int pageSize = 15, CancellationToken cancellationToken = default)
        {
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            if (otherUserId <= 0 || otherUserId == userId)
            {
                return BadRequest(new { message = "Invalid other user ID" });
            }

            var messages = await _messageService.GetThreadAsync(userId, otherUserId, cancellationToken);
            var ordered = messages.OrderByDescending(m => m.SentAt).ToList();
            var total = ordered.Count;

            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 15;

            var pageItemsDesc = ordered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Return page items in chronological order (oldest -> newest)
            var items = pageItemsDesc
                .OrderBy(m => m.SentAt)
                .ToList();

            return Ok(new { total, page, pageSize, items });
        }

        /// <summary>
        /// Send a message from the current user to another user.
        /// </summary>
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Send([FromBody] CreateMessageDto dto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            if (dto.RecipientId <= 0 || dto.RecipientId == userId)
            {
                return BadRequest(new { message = "Invalid recipient ID" });
            }

            var message = await _messageService.SendAsync(userId, dto, cancellationToken);
            return Ok(message);
        }

        /// <summary>
        /// Update a message sent by the current user.
        /// </summary>
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateMessageDto dto, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid message ID" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            var updated = await _messageService.UpdateAsync(id, userId, dto, cancellationToken);
            if (updated == null)
            {
                return NotFound(new { message = "Message not found or you do not have permission to edit it." });
            }

            return Ok(updated);
        }

        /// <summary>
        /// Delete a message sent by the current user.
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid message ID" });
            }

            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            var deleted = await _messageService.DeleteAsync(id, userId, cancellationToken);
            if (!deleted)
            {
                return NotFound(new { message = "Message not found or you do not have permission to delete it." });
            }

            return Ok(new { message = "Message deleted successfully" });
        }
    }
}

