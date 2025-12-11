using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.Interface;
using ServerSide.BLL.DTO;

namespace ServerSide.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;
        public DepartmentController(IDepartmentService departmentService) => _departmentService = departmentService;

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
            => Ok(await _departmentService.GetAllAsync(cancellationToken));

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var dept = await _departmentService.GetByIdAsync(id, cancellationToken);
            if (dept == null) return NotFound(new { message = "Department not found" });
            return Ok(dept);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(CreateDepartmentDto createDepartmentDto, CancellationToken cancellationToken)
        {
            var created = await _departmentService.CreateAsync(createDepartmentDto, cancellationToken);
            if (created == null) return BadRequest(new { message = "Failed to create department. Manager not found or invalid data." });
            
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, UpdateDepartmentDto updateDepartmentDto, CancellationToken cancellationToken)
        {
            var updated = await _departmentService.UpdateAsync(id, updateDepartmentDto, cancellationToken);
            if (!updated) return BadRequest(new { message = "Failed to update department. Department or manager not found." });

            var dept = await _departmentService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Department updated successfully", data = dept });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var deleted = await _departmentService.DeleteAsync(id, cancellationToken);
            if (!deleted) return NotFound(new { message = "Department not found" });
            return Ok(new { message = "Department deleted successfully" });
        }

        [HttpPut("status/{id}")]
        [Authorize]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken cancellationToken)
        {
            var result = await _departmentService.ToggleStatusAsync(id, cancellationToken);
            if (!result) return NotFound(new { message = "Department not found" });
            
            var dept = await _departmentService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Department status updated successfully", data = dept });
        }
    }
}

