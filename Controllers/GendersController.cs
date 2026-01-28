using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using System.Threading;

namespace ServerSide.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GendersController : ControllerBase
    {
        private readonly IGenderService _genderService;
        public GendersController(IGenderService genderService) => _genderService = genderService;

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken) 
            => Ok(await _genderService.GetAllAsync(cancellationToken));

        [HttpGet("active")]
        [Authorize]
        public async Task<IActionResult> GetAllActive(CancellationToken cancellationToken)
        {
            var activeGenders = await _genderService.GetAllAsync(cancellationToken);
            var filteredGenders = activeGenders.Where(g => g.IsActive).ToList();
            return Ok(filteredGenders);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var gender = await _genderService.GetByIdAsync(id, cancellationToken);
            if (gender == null) return NotFound(new { message = "Gender not found" });
            return Ok(gender);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] CreateGenderDto createGenderDto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var createdGender = await _genderService.CreateAsync(createGenderDto, cancellationToken);
                if (createdGender == null)
                {
                    return BadRequest(new { message = "Failed to create gender" });
                }

                return CreatedAtAction(nameof(GetById), new { id = createdGender.Id }, createdGender);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the gender", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateGenderDto updateGenderDto, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid gender ID" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updated = await _genderService.UpdateAsync(id, updateGenderDto, cancellationToken);
            if (!updated) return BadRequest(new { message = "Update failed. Gender not found." });

            var gender = await _genderService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Gender updated successfully", data = gender });
        }

        [HttpPut("status/{id}")]
        [Authorize]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid gender ID" });
            }

            var result = await _genderService.ToggleStatusAsync(id, cancellationToken);
            if (!result) return NotFound(new { message = "Gender not found" });

            var gender = await _genderService.GetByIdAsync(id, cancellationToken);
            return Ok(new { message = "Gender status updated successfully", data = gender });
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Invalid gender ID" });
            }

            try
            {
                var ok = await _genderService.DeleteAsync(id, cancellationToken);
                if (!ok) return NotFound(new { message = "Gender not found" });
                return Ok(new { message = "Gender deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the gender.", detail = ex.Message });
            }
        }
    }
}



