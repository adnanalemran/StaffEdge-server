using Microsoft.AspNetCore.Mvc;
using StaffEdge.BLL.Services;
using StaffEdge.DAL.Domain;

namespace StaffEdge.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
   
 
        public class UsersController : ControllerBase
        {
            private readonly UserService _userService;
       
        public UsersController(UserService userService) => _userService = userService;


            [HttpGet]
            public async Task<IActionResult> GetUsers() => Ok(await _userService.GetUsers());

            [HttpGet("paged")]
            public async Task<IActionResult> GetUsersPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
            {
                var result = await _userService.GetUsersPaged(page, pageSize);
                return Ok(result);
            }


            [HttpGet("{id}")]
            public async Task<IActionResult> GetUser(int id)
            {
                var user = await _userService.GetUserById(id);
                if (user == null) return NotFound();
                return Ok(user);
            }


            [HttpPost]
            public async Task<IActionResult> CreateUser(User user)
            {
                var created = await _userService.CreateUser(user);
                if (!created) return BadRequest("User already exists or invalid data");
                return Ok("User created");
            }
        

            [HttpPut("{id}")]
            public async Task<IActionResult> UpdateUser(int id, User user)
            {
                if (id != user.Id) return BadRequest();
                var updated = await _userService.UpdateUser(user);
                if (!updated) return BadRequest("Update failed");
                return Ok("User updated");
            }


            [HttpDelete("{id}")]
            public async Task<IActionResult> DeleteUser(int id)
            {
                var deleted = await _userService.DeleteUser(id);
                if (!deleted) return BadRequest("Delete failed");
                return Ok("User deleted");
            }
        }
    }
