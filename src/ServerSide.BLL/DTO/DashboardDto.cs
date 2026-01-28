using System;
using System.Collections.Generic;

namespace ServerSide.BLL.DTO
{
    public class DashboardDto
    {
        // User Statistics
        public int TotalEmployees { get; set; }
        public int ActiveEmployees { get; set; }
        public int InactiveEmployees { get; set; }

        // Leave Statistics
        public int TotalLeaves { get; set; }
        public int PendingLeaves { get; set; }
        public int ApprovedLeaves { get; set; }
        public int RejectedLeaves { get; set; }
        public int UpcomingLeaves { get; set; }

        // Work Statistics (for current month)
        public double TotalWorkHours { get; set; }
        public double AverageHoursPerDay { get; set; }
        public int WorkingDays { get; set; }
        public int AttendanceDays { get; set; }

        // Employee-specific data (for employee role)
        public EmployeeDashboardDto? EmployeeData { get; set; }

        // Admin-specific data (for admin role)
        public List<EmployeeSummaryDto>? EmployeeSummaries { get; set; }

        // Common data
        public List<HolidayDto> UpcomingHolidays { get; set; } = new List<HolidayDto>();
        public List<AnnouncementDto> RecentAnnouncements { get; set; } = new List<AnnouncementDto>();
    }

    public class EmployeeDashboardDto
    {
        public int UserId { get; set; }
        public string? Name { get; set; }
        public double TodayHours { get; set; }
        public double MonthHours { get; set; }
        public double AverageHoursPerDay { get; set; }
        public int AttendanceDays { get; set; }
        public int PendingLeaves { get; set; }
        public int UpcomingLeaves { get; set; }
        public int LeaveDaysThisMonth { get; set; }
    }

    public class EmployeeSummaryDto
    {
        public int UserId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Department { get; set; }
        public bool IsActive { get; set; }
        public double TotalHours { get; set; }
        public int AttendanceDays { get; set; }
        public int PendingLeaves { get; set; }
        public int ApprovedLeaves { get; set; }
    }
}
