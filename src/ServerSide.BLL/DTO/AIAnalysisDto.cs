using System;
using System.Collections.Generic;

namespace ServerSide.BLL.DTO
{
    public class AIAnalysisDto
    {
        public OverallInsightsDto OverallInsights { get; set; } = new();
        public EmployeeAnalyticsDto EmployeeAnalytics { get; set; } = new();
        public LeaveAnalyticsDto LeaveAnalytics { get; set; } = new();
        public AttendanceAnalyticsDto AttendanceAnalytics { get; set; } = new();
        public DepartmentAnalyticsDto DepartmentAnalytics { get; set; } = new();
        public PredictiveInsightsDto PredictiveInsights { get; set; } = new();
        public RecommendationsDto Recommendations { get; set; } = new();
        public TrendAnalysisDto TrendAnalysis { get; set; } = new();
    }

    public class OverallInsightsDto
    {
        public int TotalEmployees { get; set; }
        public int ActiveEmployees { get; set; }
        public int InactiveEmployees { get; set; }
        public double EmployeeRetentionRate { get; set; }
        public double AverageTenureMonths { get; set; }
        public int TotalDepartments { get; set; }
        public string? MostPopulatedDepartment { get; set; }
        public string? LeastPopulatedDepartment { get; set; }
        public List<KeyInsightDto> KeyInsights { get; set; } = new();
    }

    public class KeyInsightDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // "positive", "warning", "info"
        public double? Value { get; set; }
        public string? Unit { get; set; }
    }

    public class EmployeeAnalyticsDto
    {
        public double AverageAge { get; set; }
        public GenderDistributionDto GenderDistribution { get; set; } = new();
        public EmploymentTypeDistributionDto EmploymentTypeDistribution { get; set; } = new();
        public DepartmentDistributionDto DepartmentDistribution { get; set; } = new();
        public List<TopPerformerDto> TopPerformers { get; set; } = new();
        public List<EmployeeAtRiskDto> EmployeesAtRisk { get; set; } = new();
        public SalaryAnalyticsDto SalaryAnalytics { get; set; } = new();
    }

    public class GenderDistributionDto
    {
        public int Male { get; set; }
        public int Female { get; set; }
        public int Other { get; set; }
        public int Unknown { get; set; }
    }

    public class EmploymentTypeDistributionDto
    {
        public int FullTime { get; set; }
        public int PartTime { get; set; }
        public int Contract { get; set; }
        public int Intern { get; set; }
    }

    public class DepartmentDistributionDto
    {
        public List<DepartmentCountDto> Departments { get; set; } = new();
    }

    public class DepartmentCountDto
    {
        public string DepartmentName { get; set; } = string.Empty;
        public int EmployeeCount { get; set; }
        public double Percentage { get; set; }
    }

    public class TopPerformerDto
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public double PerformanceScore { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public class EmployeeAtRiskDto
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string RiskReason { get; set; } = string.Empty;
        public string RiskLevel { get; set; } = string.Empty; // "low", "medium", "high"
    }

    public class SalaryAnalyticsDto
    {
        public decimal AverageSalary { get; set; }
        public decimal MedianSalary { get; set; }
        public decimal MinSalary { get; set; }
        public decimal MaxSalary { get; set; }
        public decimal SalaryRange { get; set; }
        public List<SalaryByDepartmentDto> SalaryByDepartment { get; set; } = new();
    }

    public class SalaryByDepartmentDto
    {
        public string DepartmentName { get; set; } = string.Empty;
        public decimal AverageSalary { get; set; }
        public int EmployeeCount { get; set; }
    }

    public class LeaveAnalyticsDto
    {
        public int TotalLeaveRequests { get; set; }
        public int PendingRequests { get; set; }
        public int ApprovedRequests { get; set; }
        public int RejectedRequests { get; set; }
        public double ApprovalRate { get; set; }
        public double AverageLeaveDays { get; set; }
        public List<LeaveTrendDto> MonthlyTrends { get; set; } = new();
        public List<LeaveByDepartmentDto> LeaveByDepartment { get; set; } = new();
        public List<LeaveByTypeDto> LeaveByType { get; set; } = new();
        public PeakLeavePeriodDto PeakLeavePeriod { get; set; } = new();
    }

    public class LeaveTrendDto
    {
        public string Month { get; set; } = string.Empty;
        public int Pending { get; set; }
        public int Approved { get; set; }
        public int Rejected { get; set; }
        public int Total { get; set; }
    }

    public class LeaveByDepartmentDto
    {
        public string DepartmentName { get; set; } = string.Empty;
        public int TotalLeaves { get; set; }
        public double AverageDaysPerEmployee { get; set; }
    }

    public class LeaveByTypeDto
    {
        public string LeaveTypeName { get; set; } = string.Empty;
        public int Count { get; set; }
        public double Percentage { get; set; }
    }

    public class PeakLeavePeriodDto
    {
        public string Month { get; set; } = string.Empty;
        public int LeaveCount { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public class AttendanceAnalyticsDto
    {
        public double AverageAttendanceRate { get; set; }
        public double AverageWorkHours { get; set; }
        public int TotalAttendanceRecords { get; set; }
        public List<AttendanceTrendDto> DailyTrends { get; set; } = new();
        public List<AttendanceByDepartmentDto> AttendanceByDepartment { get; set; } = new();
        public LateArrivalAnalysisDto LateArrivalAnalysis { get; set; } = new();
        public WorkLocationDistributionDto WorkLocationDistribution { get; set; } = new();
    }

    public class AttendanceTrendDto
    {
        public DateTime Date { get; set; }
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
        public int LateCount { get; set; }
        public double AverageHours { get; set; }
    }

    public class AttendanceByDepartmentDto
    {
        public string DepartmentName { get; set; } = string.Empty;
        public double AttendanceRate { get; set; }
        public double AverageHours { get; set; }
        public int EmployeeCount { get; set; }
    }

    public class LateArrivalAnalysisDto
    {
        public int TotalLateArrivals { get; set; }
        public double LateArrivalRate { get; set; }
        public List<EmployeeLateCountDto> TopLateArrivers { get; set; } = new();
        public string? MostCommonLateTime { get; set; }
    }

    public class EmployeeLateCountDto
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int LateCount { get; set; }
    }

    public class WorkLocationDistributionDto
    {
        public int OfficeCount { get; set; }
        public int RemoteCount { get; set; }
        public int OnSiteCount { get; set; }
        public double RemoteWorkPercentage { get; set; }
    }

    public class DepartmentAnalyticsDto
    {
        public List<DepartmentPerformanceDto> DepartmentPerformance { get; set; } = new();
        public List<DepartmentWorkloadDto> DepartmentWorkload { get; set; } = new();
    }

    public class DepartmentPerformanceDto
    {
        public string DepartmentName { get; set; } = string.Empty;
        public int EmployeeCount { get; set; }
        public double AverageAttendanceRate { get; set; }
        public double AverageLeaveDays { get; set; }
        public double PerformanceScore { get; set; }
    }

    public class DepartmentWorkloadDto
    {
        public string DepartmentName { get; set; } = string.Empty;
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int PendingTasks { get; set; }
        public double CompletionRate { get; set; }
    }

    public class PredictiveInsightsDto
    {
        public List<PredictionDto> Predictions { get; set; } = new();
        public ForecastLeaveDto ForecastLeave { get; set; } = new();
        public ForecastAttendanceDto ForecastAttendance { get; set; } = new();
    }

    public class PredictionDto
    {
        public string Category { get; set; } = string.Empty;
        public string Prediction { get; set; } = string.Empty;
        public double Confidence { get; set; }
        public DateTime? PredictedDate { get; set; }
    }

    public class ForecastLeaveDto
    {
        public string NextMonth { get; set; } = string.Empty;
        public int PredictedLeaveRequests { get; set; }
        public double Confidence { get; set; }
        public string? PeakWeek { get; set; }
    }

    public class ForecastAttendanceDto
    {
        public double PredictedAttendanceRate { get; set; }
        public double PredictedAverageHours { get; set; }
        public double Confidence { get; set; }
    }

    public class RecommendationsDto
    {
        public List<RecommendationDto> Recommendations { get; set; } = new();
        public List<ActionItemDto> ActionItems { get; set; } = new();
    }

    public class RecommendationDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty; // "low", "medium", "high"
        public string? Impact { get; set; }
    }

    public class ActionItemDto
    {
        public string Action { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
    }

    public class TrendAnalysisDto
    {
        public List<MonthlyTrendDto> EmployeeTrends { get; set; } = new();
        public List<MonthlyTrendDto> LeaveTrends { get; set; } = new();
        public List<MonthlyTrendDto> AttendanceTrends { get; set; } = new();
        public List<MonthlyTrendDto> TaskTrends { get; set; } = new();
    }

    public class MonthlyTrendDto
    {
        public string Month { get; set; } = string.Empty;
        public double Value { get; set; }
        public double? PreviousValue { get; set; }
        public double ChangePercentage { get; set; }
        public string Trend { get; set; } = string.Empty; // "up", "down", "stable"
    }
}
