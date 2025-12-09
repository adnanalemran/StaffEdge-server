using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StaffEdge.BLL.Interface;

namespace StaffEdge.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;
        public DepartmentController(IDepartmentService departmentService) => _departmentService = departmentService;
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
            => Ok(await _departmentService.GetAllAsync(cancellationToken));


        [HttpPost]
        public async Task<IActionResult> Create(StaffEdge.BLL.DTO.DepartmentDto departmentDto, CancellationToken cancellationToken)
        {
            var ok = await _departmentService.CreateAsync(departmentDto, cancellationToken);
            if (!ok) return BadRequest();
            return Ok(departmentDto);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var ok = await _departmentService.DeleteAsync(id, cancellationToken);
            if (!ok) return BadRequest();
            return Ok();
        }

        [HttpPut("status/{id}")]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken cancellationToken)
        {
            var result = await _departmentService.ToggleStatusAsync(id, cancellationToken);
            if (!result) return BadRequest();
            return Ok(new { message = "Update !" });
        }

    }
}
