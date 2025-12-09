using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StaffEdge.BLL.Interface;
using StaffEdge.BLL.DTO;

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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var dept = await _departmentService.GetByIdAsync(id, cancellationToken);
            if (dept == null) return NotFound();
            return Ok(dept);
        }

        [HttpPost]
        public async Task<IActionResult> Create(DepartmentDto departmentDto, CancellationToken cancellationToken)
        {
            var ok = await _departmentService.CreateAsync(departmentDto, cancellationToken);
            if (!ok) return BadRequest();
            // return created resource
            return CreatedAtAction(nameof(GetById), new { id = 0 }, departmentDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, DepartmentDto departmentDto, CancellationToken cancellationToken)
        {
            var updated = await _departmentService.UpdateAsync(id, departmentDto, cancellationToken);
            if (!updated) return BadRequest();

            var dept = await _departmentService.GetByIdAsync(id, cancellationToken);
            if (dept == null) return NotFound();
            return Ok(new { message = "Department updated", data = dept });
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
