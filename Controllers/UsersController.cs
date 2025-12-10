using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using System.Threading;

namespace ServerSide.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService) => _userService = userService;
    
        [HttpGet]
        public async Task<IActionResult> GetUsers(CancellationToken cancellationToken) 
            => Ok(await _userService.GetUsersAsync(cancellationToken));

        [Authorize]
        [HttpGet("paged")]
        public async Task<IActionResult> GetUsersPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        {
            var result = await _userService.GetUsersPagedAsync(page, pageSize, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id, CancellationToken cancellationToken)
        {
            var user = await _userService.GetUserByIdAsync(id, cancellationToken);
            if (user == null) return NotFound(new { message = "User not found" });
            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserDto createUserDto, CancellationToken cancellationToken)
        {
            var created = await _userService.CreateUserAsync(createUserDto, cancellationToken);
            if (!created) return BadRequest(new { message = "User already exists or invalid data" });
            return Ok(new { message = "User created successfully" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UpdateUserDto updateUserDto, CancellationToken cancellationToken)
        {
            var updated = await _userService.UpdateUserAsync(id, updateUserDto, cancellationToken);
            if (!updated) return BadRequest(new { message = "Update failed" });

            var user = await _userService.GetUserByIdAsync(id, cancellationToken);
            return Ok(new { message = "User updated successfully", data = user });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id, CancellationToken cancellationToken)
        {
            var deleted = await _userService.DeleteUserAsync(id, cancellationToken);
            if (!deleted) return NotFound(new { message = "User not found" });
            return Ok(new { message = "User deleted successfully" });
        }
    }
}

