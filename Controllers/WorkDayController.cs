using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StaffEdge.BLL.DTO;
using StaffEdge.BLL.Interface;
using StaffEdge.BLL.Services;
using StaffEdge.DAL.Interface;

namespace StaffEdge.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkDayController : ControllerBase
    {
     
        private readonly IWorkDayService _workDayService;

        public WorkDayController(IWorkDayService workdayservice) => _workDayService = workdayservice;
        

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
            => Ok(await _workDayService.GetAllAsync(cancellationToken));
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var workday = await _workDayService.GetByIdAsync(id, cancellationToken);
            if (workday == null) return NotFound();
            return Ok(workday);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateGenderDto createGenderDto, CancellationToken cancellationToken)
        {
            var ok = await _workDayService.CreateAsync(createGenderDto, cancellationToken);
            if (!ok) return BadRequest();
            return Ok(createGenderDto);
        }

    }
}
