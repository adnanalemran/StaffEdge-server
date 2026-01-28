using System;

namespace ServerSide.BLL.DTO
{
    public class WorkSheetDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime Date { get; set; }
        public string Task { get; set; } = string.Empty;
        public decimal WorkingHours { get; set; }
        public string WorkLocation { get; set; } = "office";
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? CreatedBy { get; set; }
    }

    public class CreateWorkSheetDto
    {
        public int EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public string Task { get; set; } = string.Empty;
        public decimal WorkingHours { get; set; }
        public string WorkLocation { get; set; } = "office";
    }

    public class UpdateWorkSheetDto
    {
        public DateTime? Date { get; set; }
        public string? Task { get; set; }
        public decimal? WorkingHours { get; set; }
        public string? WorkLocation { get; set; }
    }

    public class ImportResultDto
    {
        public int TotalRows { get; set; }
        public int SuccessCount { get; set; }
        public int ErrorCount { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public List<WorkSheetDto> ImportedRecords { get; set; } = new List<WorkSheetDto>();
    }

    public class BulkCreateWorkSheetDto
    {
        public List<CreateWorkSheetDto> Records { get; set; } = new List<CreateWorkSheetDto>();
    }
}
