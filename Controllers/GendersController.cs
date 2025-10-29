using Microsoft.AspNetCore.Mvc;
using StaffEdge.BLL.Services;
using StaffEdge.DAL.Domain;
using System.Threading;
using System.Threading.Tasks;

namespace StaffEdge.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GendersController : ControllerBase
    {
        private readonly GenderService _genderService;
        public GendersController(GenderService genderService) => _genderService = genderService;

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken) => Ok(await _genderService.GetAllAsync(cancellationToken));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var gender = await _genderService.GetByIdAsync(id, cancellationToken);
            if (gender == null) return NotFound();
            return Ok(gender);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Gender gender, CancellationToken cancellationToken)
        {
            var ok = await _genderService.CreateAsync(gender, cancellationToken);
            if (!ok) return BadRequest();
            return Ok(gender);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Gender gender, CancellationToken cancellationToken)
        {
            if (id != gender.Id) return BadRequest();
            var ok = await _genderService.UpdateAsync(gender, cancellationToken);
            if (!ok) return BadRequest();
            return Ok(gender);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var ok = await _genderService.DeleteAsync(id, cancellationToken);
            if (!ok) return BadRequest();
            return Ok();
        }
    }
}


