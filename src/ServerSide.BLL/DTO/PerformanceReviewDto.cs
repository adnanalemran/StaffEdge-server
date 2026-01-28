using System;

namespace ServerSide.BLL.DTO
{
    public class PerformanceReviewDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public int ReviewerId { get; set; }
        public string? ReviewerName { get; set; }
        public DateTime ReviewDate { get; set; }
        public string ReviewPeriod { get; set; } = string.Empty;
        public string? Strengths { get; set; }
        public string? AreasForImprovement { get; set; }
        public string? Goals { get; set; }
        public string? Comments { get; set; }
        public decimal? OverallRating { get; set; }
        public int Status { get; set; }
        public string? StatusName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CreatePerformanceReviewDto
    {
        public int EmployeeId { get; set; }
        public DateTime ReviewDate { get; set; }
        public string ReviewPeriod { get; set; } = string.Empty;
        public string? Strengths { get; set; }
        public string? AreasForImprovement { get; set; }
        public string? Goals { get; set; }
        public string? Comments { get; set; }
        public decimal? OverallRating { get; set; }
    }
}
