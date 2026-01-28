using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.Controllers.Extensions;

namespace ServerSide.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetByUser([FromQuery] bool? isRead, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        {
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            var notifications = await _notificationService.GetByUserAsync(userId, isRead, cancellationToken);
            
            // Simple in-memory pagination (results already sorted desc)
            var total = notifications.Count;
            var items = notifications
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Ok(new { total, page, pageSize, items });
        }

        [HttpGet("unread-count")]
        [Authorize]
        public async Task<IActionResult> GetUnreadCount(CancellationToken cancellationToken)
        {
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            var count = await _notificationService.GetUnreadCountAsync(userId, cancellationToken);
            return Ok(new { count });
        }

        [HttpPut("{id}/read")]
        [Authorize]
        public async Task<IActionResult> MarkAsRead(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid notification ID" });
            }

            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            var marked = await _notificationService.MarkAsReadAsync(id, userId, cancellationToken);
            if (!marked) return NotFound(new { message = "Notification not found" });

            return Ok(new { message = "Notification marked as read" });
        }

        [HttpPut("read-all")]
        [Authorize]
        public async Task<IActionResult> MarkAllAsRead(CancellationToken cancellationToken)
        {
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            await _notificationService.MarkAllAsReadAsync(userId, cancellationToken);
            return Ok(new { message = "All notifications marked as read" });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid notification ID" });
            }

            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            var deleted = await _notificationService.DeleteAsync(id, userId, cancellationToken);
            if (!deleted) return NotFound(new { message = "Notification not found" });

            return Ok(new { message = "Notification deleted successfully" });
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] CreateNotificationDto dto, CancellationToken cancellationToken)
        {
            // Only admins can create notifications
            var adminCheck = this.RequireAdmin();
            if (adminCheck != null) return adminCheck;

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var notification = await _notificationService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetByUser), new { }, new { message = "Notification created successfully", data = notification });
        }
    }
}
