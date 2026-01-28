using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;

namespace ServerSide.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookmarkController : ControllerBase
    {
        private readonly IBookmarkService _bookmarkService;

        public BookmarkController(IBookmarkService bookmarkService)
        {
            _bookmarkService = bookmarkService;
        }

        // GET: api/Bookmark
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var bookmarks = await _bookmarkService.GetAllAsync(cancellationToken);
            return Ok(bookmarks);
        }

        // GET: api/Bookmark/user/5
        [HttpGet("user/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetByUser(int userId, CancellationToken cancellationToken)
        {
            var bookmarks = await _bookmarkService.GetByUserAsync(userId, cancellationToken);
            return Ok(bookmarks);
        }

        // GET: api/Bookmark/5
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid bookmark ID" });
            }

            var bookmark = await _bookmarkService.GetByIdAsync(id, cancellationToken);
            if (bookmark == null) return NotFound(new { message = "Bookmark not found" });
            return Ok(bookmark);
        }

        // POST: api/Bookmark
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] BookmarkDto bookmarkDto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ok = await _bookmarkService.CreateAsync(bookmarkDto, cancellationToken);
            if (!ok) return BadRequest(new { message = "Failed to create bookmark" });
            return Ok(bookmarkDto);
        }

        // PUT: api/Bookmark/5
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] BookmarkDto bookmarkDto, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid bookmark ID" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updated = await _bookmarkService.UpdateAsync(id, bookmarkDto, cancellationToken);
            if (!updated) return BadRequest(new { message = "Update failed. Bookmark not found." });

            var bookmark = await _bookmarkService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Bookmark updated successfully", data = bookmark });
        }

        // DELETE: api/Bookmark/5
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid bookmark ID" });
            }

            try
            {
                var ok = await _bookmarkService.DeleteAsync(id, cancellationToken);
                if (!ok) return NotFound(new { message = "Bookmark not found" });
                return Ok(new { message = "Bookmark deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the bookmark.", detail = ex.Message });
            }
        }
    }
}
