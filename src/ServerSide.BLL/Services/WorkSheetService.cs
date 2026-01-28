using Microsoft.EntityFrameworkCore;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Services
{
    public class WorkSheetService : IWorkSheetService
    {
        private readonly IWorkSheetRepository _workSheetRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public WorkSheetService(
            IWorkSheetRepository workSheetRepository,
            IUserRepository userRepository,
            IUnitOfWork unitOfWork)
        {
            _workSheetRepository = workSheetRepository;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<WorkSheetDto> CreateAsync(CreateWorkSheetDto dto, int createdBy, CancellationToken cancellationToken = default)
        {
            var workSheet = new WorkSheet
            {
                EmployeeId = dto.EmployeeId,
                Date = dto.Date.Date,
                Task = dto.Task,
                WorkingHours = dto.WorkingHours,
                WorkLocation = dto.WorkLocation ?? "office",
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await _workSheetRepository.Create(workSheet);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return await MapToDtoAsync(workSheet, cancellationToken);
        }

        public async Task<WorkSheetDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var workSheet = await _workSheetRepository.Get(w => w.Id == id);
            if (workSheet == null) return null;
            
            // Load employee if not already loaded
            if (workSheet.Employee == null)
            {
                workSheet.Employee = await _userRepository.GetByIdAsync(workSheet.EmployeeId, cancellationToken);
            }
            
            return await MapToDtoAsync(workSheet, cancellationToken);
        }

        public async Task<List<WorkSheetDto>> GetByEmployeeAsync(int employeeId, DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default)
        {
            var workSheets = await _workSheetRepository.GetByEmployeeAsync(employeeId, startDate, endDate, cancellationToken);
            var result = new List<WorkSheetDto>();

            foreach (var ws in workSheets)
            {
                result.Add(await MapToDtoAsync(ws, cancellationToken));
            }

            return result;
        }

        public async Task<List<WorkSheetDto>> GetAllAsync(DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default)
        {
            Expression<Func<WorkSheet, bool>>? filter = null;
            
            if (startDate.HasValue || endDate.HasValue)
            {
                var start = startDate?.Date ?? DateTime.MinValue;
                var end = endDate?.Date ?? DateTime.MaxValue;
                filter = w => w.Date >= start && w.Date <= end;
            }

            var allWorkSheets = await _workSheetRepository.GetAll(filter);

            // Load employees for all work sheets
            var employeeIds = allWorkSheets.Select(w => w.EmployeeId).Distinct().ToList();
            var employees = new Dictionary<int, User?>();
            foreach (var empId in employeeIds)
            {
                var emp = await _userRepository.GetByIdAsync(empId, cancellationToken);
                employees[empId] = emp;
            }

            var result = new List<WorkSheetDto>();
            foreach (var ws in allWorkSheets)
            {
                ws.Employee = employees.GetValueOrDefault(ws.EmployeeId);
                result.Add(await MapToDtoAsync(ws, cancellationToken));
            }

            return result.OrderBy(w => w.Date).ThenBy(w => w.EmployeeId).ToList();
        }

        public async Task<WorkSheetDto> UpdateAsync(int id, UpdateWorkSheetDto dto, CancellationToken cancellationToken = default)
        {
            var workSheet = await _workSheetRepository.Get(w => w.Id == id);
            if (workSheet == null)
            {
                throw new KeyNotFoundException($"WorkSheet with ID {id} not found.");
            }

            // Load employee if needed
            if (workSheet.Employee == null)
            {
                workSheet.Employee = await _userRepository.GetByIdAsync(workSheet.EmployeeId, cancellationToken);
            }

            if (dto.Date.HasValue)
                workSheet.Date = dto.Date.Value.Date;
            if (!string.IsNullOrEmpty(dto.Task))
                workSheet.Task = dto.Task;
            if (dto.WorkingHours.HasValue)
                workSheet.WorkingHours = dto.WorkingHours.Value;
            if (!string.IsNullOrEmpty(dto.WorkLocation))
                workSheet.WorkLocation = dto.WorkLocation;

            workSheet.UpdatedAt = DateTime.UtcNow;

            await _workSheetRepository.Update(workSheet);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return await MapToDtoAsync(workSheet, cancellationToken);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var workSheet = await _workSheetRepository.Get(w => w.Id == id);
            if (workSheet == null)
            {
                return false;
            }

            await _workSheetRepository.Remove(workSheet);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<ImportResultDto> ImportFromFileAsync(byte[] fileContent, string fileName, int createdBy, CancellationToken cancellationToken = default)
        {
            var result = new ImportResultDto();
            var errors = new List<string>();
            var importedRecords = new List<WorkSheetDto>();

            try
            {
                var extension = Path.GetExtension(fileName).ToLower();
                List<ImportRow> rows;

                if (extension == ".csv")
                {
                    rows = ParseCsv(fileContent);
                }
                else if (extension == ".xlsx" || extension == ".xls")
                {
                    // For Excel files, you would need a library like EPPlus or ClosedXML
                    // For now, we'll throw a not implemented exception
                    throw new NotSupportedException("Excel file import is not yet implemented. Please use CSV format.");
                }
                else
                {
                    throw new ArgumentException($"Unsupported file format: {extension}. Please use CSV format.");
                }

                result.TotalRows = rows.Count;

                foreach (var row in rows)
                {
                    try
                    {
                        // Validate and create work sheet
                        var dto = new CreateWorkSheetDto
                        {
                            EmployeeId = row.EmployeeId,
                            Date = row.Date,
                            Task = row.Task,
                            WorkingHours = row.WorkingHours,
                            WorkLocation = row.WorkLocation ?? "office"
                        };

                        // Validate employee exists
                        var employee = await _userRepository.GetByIdAsync(dto.EmployeeId, cancellationToken);
                        if (employee == null)
                        {
                            errors.Add($"Row {row.RowNumber}: Employee ID {dto.EmployeeId} not found.");
                            result.ErrorCount++;
                            continue;
                        }

                        // Check for duplicates
                        var exists = await _workSheetRepository.ExistsAsync(dto.EmployeeId, dto.Date, dto.Task, cancellationToken);
                        if (exists)
                        {
                            errors.Add($"Row {row.RowNumber}: Duplicate record (Employee: {dto.EmployeeId}, Date: {dto.Date:yyyy-MM-dd}, Task: {dto.Task}).");
                            result.ErrorCount++;
                            continue;
                        }

                        var created = await CreateAsync(dto, createdBy, cancellationToken);
                        importedRecords.Add(created);
                        result.SuccessCount++;
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"Row {row.RowNumber}: {ex.Message}");
                        result.ErrorCount++;
                    }
                }

                result.Errors = errors;
                result.ImportedRecords = importedRecords;
            }
            catch (Exception ex)
            {
                errors.Add($"Import failed: {ex.Message}");
                result.Errors = errors;
            }

            return result;
        }

        public async Task<ImportResultDto> BulkCreateAsync(List<CreateWorkSheetDto> records, int createdBy, CancellationToken cancellationToken = default)
        {
            var result = new ImportResultDto
            {
                TotalRows = records.Count
            };
            var errors = new List<string>();
            var importedRecords = new List<WorkSheetDto>();

            foreach (var dto in records)
            {
                try
                {
                    // Validate employee exists
                    var employee = await _userRepository.GetByIdAsync(dto.EmployeeId, cancellationToken);
                    if (employee == null)
                    {
                        errors.Add($"Employee ID {dto.EmployeeId} not found.");
                        result.ErrorCount++;
                        continue;
                    }

                    // Check for duplicates
                    var exists = await _workSheetRepository.ExistsAsync(dto.EmployeeId, dto.Date, dto.Task, cancellationToken);
                    if (exists)
                    {
                        errors.Add($"Duplicate record (Employee: {dto.EmployeeId}, Date: {dto.Date:yyyy-MM-dd}, Task: {dto.Task}).");
                        result.ErrorCount++;
                        continue;
                    }

                    var created = await CreateAsync(dto, createdBy, cancellationToken);
                    importedRecords.Add(created);
                    result.SuccessCount++;
                }
                catch (Exception ex)
                {
                    errors.Add($"Error creating record for Employee {dto.EmployeeId}, Date {dto.Date:yyyy-MM-dd}: {ex.Message}");
                    result.ErrorCount++;
                }
            }

            result.Errors = errors;
            result.ImportedRecords = importedRecords;
            return result;
        }

        public async Task<byte[]> ExportToCsvAsync(DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default)
        {
            var workSheets = await GetAllAsync(startDate, endDate, cancellationToken);

            var csv = new StringBuilder();
            csv.AppendLine("EmployeeId,EmployeeName,Date,Task,WorkingHours,WorkLocation");

            foreach (var ws in workSheets)
            {
                csv.AppendLine($"{ws.EmployeeId},\"{ws.EmployeeName}\",{ws.Date:yyyy-MM-dd},\"{ws.Task}\",{ws.WorkingHours},\"{ws.WorkLocation}\"");
            }

            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        private List<ImportRow> ParseCsv(byte[] fileContent)
        {
            var rows = new List<ImportRow>();
            var content = Encoding.UTF8.GetString(fileContent);
            var lines = content.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);

            // Skip header row
            for (int i = 1; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (string.IsNullOrEmpty(line))
                    continue;

                var columns = ParseCsvLine(line);
                if (columns.Count < 4)
                {
                    throw new FormatException($"Row {i + 1}: Invalid format. Expected at least 4 columns (EmployeeId, Date, Task, WorkingHours).");
                }

                try
                {
                    var row = new ImportRow
                    {
                        RowNumber = i + 1,
                        EmployeeId = int.Parse(columns[0].Trim()),
                        Date = DateTime.Parse(columns[1].Trim()),
                        Task = columns[2].Trim().Trim('"'),
                        WorkingHours = decimal.Parse(columns[3].Trim(), CultureInfo.InvariantCulture),
                        WorkLocation = columns.Count > 4 ? columns[4].Trim().Trim('"') : "office"
                    };

                    rows.Add(row);
                }
                catch (Exception ex)
                {
                    throw new FormatException($"Row {i + 1}: Error parsing data - {ex.Message}");
                }
            }

            return rows;
        }

        private List<string> ParseCsvLine(string line)
        {
            var columns = new List<string>();
            var currentColumn = new StringBuilder();
            var inQuotes = false;

            foreach (var ch in line)
            {
                if (ch == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (ch == ',' && !inQuotes)
                {
                    columns.Add(currentColumn.ToString());
                    currentColumn.Clear();
                }
                else
                {
                    currentColumn.Append(ch);
                }
            }

            columns.Add(currentColumn.ToString());
            return columns;
        }

        private async Task<WorkSheetDto> MapToDtoAsync(WorkSheet workSheet, CancellationToken cancellationToken)
        {
            // If Employee is already loaded, use it; otherwise fetch
            User? employee = workSheet.Employee;
            if (employee == null)
            {
                employee = await _userRepository.GetByIdAsync(workSheet.EmployeeId);
            }

            return new WorkSheetDto
            {
                Id = workSheet.Id,
                EmployeeId = workSheet.EmployeeId,
                EmployeeName = employee?.Name,
                Date = workSheet.Date,
                Task = workSheet.Task,
                WorkingHours = workSheet.WorkingHours,
                WorkLocation = workSheet.WorkLocation,
                CreatedAt = workSheet.CreatedAt,
                UpdatedAt = workSheet.UpdatedAt,
                CreatedBy = workSheet.CreatedBy
            };
        }

        private class ImportRow
        {
            public int RowNumber { get; set; }
            public int EmployeeId { get; set; }
            public DateTime Date { get; set; }
            public string Task { get; set; } = string.Empty;
            public decimal WorkingHours { get; set; }
            public string? WorkLocation { get; set; }
        }
    }
}
