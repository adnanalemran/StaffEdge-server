using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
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
        [Authorize]
        public async Task<IActionResult> GetUsers(CancellationToken cancellationToken) 
            => Ok(await _userService.GetUsersAsync(cancellationToken));

        [HttpGet("active")]
        [Authorize]
        public async Task<IActionResult> GetActiveUsers(CancellationToken cancellationToken)
        {
            var users = await _userService.GetUsersAsync(cancellationToken);
            var activeUsers = users.Where(u => u.UserRole == Role.Admin || u.UserRole == Role.Employee).ToList();
            return Ok(activeUsers);
        }
            

        [Authorize]
        [HttpGet("paged")]
        public async Task<IActionResult> GetUsersPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        {
            var result = await _userService.GetUsersPagedAsync(page, pageSize, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetUser(int id, CancellationToken cancellationToken)
        {
            var user = await _userService.GetUserByIdAsync(id, cancellationToken);
            if (user == null) return NotFound(new { message = "User not found" });
            return Ok(user);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateUser(CreateUserDto createUserDto, CancellationToken cancellationToken)
        {
            var created = await _userService.CreateUserAsync(createUserDto, cancellationToken);
            if (!created) return BadRequest(new { message = "User already exists or invalid data" });
            return Ok(new { message = "User created successfully" });
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateUser(int id, UpdateUserDto updateUserDto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updated = await _userService.UpdateUserAsync(id, updateUserDto, cancellationToken);
            if (!updated) return BadRequest(new { message = "Update failed. User not found or email already exists." });

            var user = await _userService.GetUserByIdAsync(id, cancellationToken);
            return Ok(new { message = "User updated successfully", data = user });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteUser(int id, CancellationToken cancellationToken)
        {
            try
            {
                var deleted = await _userService.DeleteUserAsync(id, cancellationToken);
                if (!deleted) return NotFound(new { message = "User not found" });
                return Ok(new { message = "User deleted successfully" });
            }
            catch (InvalidOperationException ex)
            {
                // Extract department information from exception data
                var departments = new List<object>();
                if (ex.Data.Contains("DepartmentCount") && ex.Data["DepartmentCount"] != null)
                {
                    var count = (int)ex.Data["DepartmentCount"]!;
                    var ids = ex.Data["DepartmentIds"]?.ToString()?.Split(',') ?? Array.Empty<string>();
                    
                    for (int i = 0; i < count && i < ids.Length; i++)
                    {
                        if (int.TryParse(ids[i], out int deptId) && ex.Data.Contains($"Dept_{deptId}"))
                        {
                            departments.Add(new { Id = deptId, Name = ex.Data[$"Dept_{deptId}"] });
                        }
                    }
                }

                if (departments.Any())
                {
                    return BadRequest(new 
                    { 
                        message = ex.Message,
                        departments = departments
                    });
                }
                
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the user.", detail = ex.Message });
            }
        }

        /// <summary>
        /// Invite a new user to join the team by sending them an email invitation with login credentials
        /// </summary>
        [HttpPost("invite")]
        [AllowAnonymous]
        public async Task<IActionResult> InviteUser([FromBody] InviteUserDto inviteUserDto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var (success, generatedPassword, errorMessage) = await _userService.InviteUserAsync(inviteUserDto, cancellationToken);

            if (!success)
            {
                return BadRequest(new { message = errorMessage ?? "Failed to invite user" });
            }

            // Return success response (password is sent via email, but also returned for admin reference)
            return Ok(new 
            { 
                message = "User invited successfully. Invitation email sent.",
                email = inviteUserDto.Email,
                roleId = inviteUserDto.RoleId,
                generatedPassword = generatedPassword // Include password in response for admin reference
            });
        }

        [HttpGet("check/{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> CheckUserExists(int id, CancellationToken cancellationToken)
        {
            var user = await _userService.GetUserByIdAsync(id, cancellationToken);
            return Ok(new { 
                exists = user != null, 
                userId = id,
                user = user
            });
        }
    }
}

