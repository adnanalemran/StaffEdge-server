using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.Controllers.Extensions;
using ServerSide.DAL.Domain;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WorkSheetController : ControllerBase
    {
        private readonly IWorkSheetService _workSheetService;

        public WorkSheetController(IWorkSheetService workSheetService)
        {
            _workSheetService = workSheetService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateWorkSheetDto dto, CancellationToken cancellationToken)
        {
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var workSheet = await _workSheetService.CreateAsync(dto, userId, cancellationToken);
                return Ok(new { message = "Work sheet created successfully", data = workSheet });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var workSheet = await _workSheetService.GetByIdAsync(id, cancellationToken);
            if (workSheet == null)
            {
                return NotFound(new { message = "Work sheet not found" });
            }

            return Ok(workSheet);
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetByEmployee(int employeeId, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, CancellationToken cancellationToken)
        {
            var workSheets = await _workSheetService.GetByEmployeeAsync(employeeId, startDate, endDate, cancellationToken);
            return Ok(workSheets);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, CancellationToken cancellationToken)
        {
            var workSheets = await _workSheetService.GetAllAsync(startDate, endDate, cancellationToken);
            return Ok(workSheets);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateWorkSheetDto dto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var workSheet = await _workSheetService.UpdateAsync(id, dto, cancellationToken);
                return Ok(new { message = "Work sheet updated successfully", data = workSheet });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "Work sheet not found" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var deleted = await _workSheetService.DeleteAsync(id, cancellationToken);
            if (!deleted)
            {
                return NotFound(new { message = "Work sheet not found" });
            }

            return Ok(new { message = "Work sheet deleted successfully" });
        }

        [HttpPost("import")]
        public async Task<IActionResult> Import(IFormFile file, CancellationToken cancellationToken)
        {
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "No file uploaded" });
            }

            if (file.Length > 10 * 1024 * 1024) // 10MB limit
            {
                return BadRequest(new { message = "File size exceeds 10MB limit" });
            }

            try
            {
                using var memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream, cancellationToken);
                var fileContent = memoryStream.ToArray();

                var result = await _workSheetService.ImportFromFileAsync(fileContent, file.FileName, userId, cancellationToken);

                return Ok(new
                {
                    message = $"Import completed. {result.SuccessCount} records imported, {result.ErrorCount} errors.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Import failed: {ex.Message}" });
            }
        }

        [HttpPost("bulk")]
        public async Task<IActionResult> BulkCreate([FromBody] BulkCreateWorkSheetDto dto, CancellationToken cancellationToken)
        {
            if (this.RequireUserId(out int userId) != null)
            {
                return Unauthorized(new { message = "Invalid user token" });
            }

            if (!ModelState.IsValid || dto.Records == null || dto.Records.Count == 0)
            {
                return BadRequest(new { message = "Invalid request. Records array is required." });
            }

            try
            {
                var result = await _workSheetService.BulkCreateAsync(dto.Records, userId, cancellationToken);
                return Ok(new
                {
                    message = $"Bulk import completed. {result.SuccessCount} records created, {result.ErrorCount} errors.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Bulk import failed: {ex.Message}" });
            }
        }

        [HttpGet("export")]
        public async Task<IActionResult> Export([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, CancellationToken cancellationToken)
        {
            try
            {
                var csvContent = await _workSheetService.ExportToCsvAsync(startDate, endDate, cancellationToken);
                var fileName = $"worksheet-export-{DateTime.UtcNow:yyyyMMdd-HHmmss}.csv";

                return File(csvContent, "text/csv", fileName);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Export failed: {ex.Message}" });
            }
        }
    }
}
