using Microsoft.EntityFrameworkCore;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Data;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUserRepository _userRepository;
        private readonly ILeaveRepository _leaveRepository;
        private readonly IHolidayRepository _holidayRepository;
        private readonly IAnnouncementRepository _announcementRepository;
        private readonly AppDbContext _context;

        public DashboardService(
            IUserRepository userRepository,
            ILeaveRepository leaveRepository,
            IHolidayRepository holidayRepository,
            IAnnouncementRepository announcementRepository,
            AppDbContext context)
        {
            _userRepository = userRepository;
            _leaveRepository = leaveRepository;
            _holidayRepository = holidayRepository;
            _announcementRepository = announcementRepository;
            _context = context;
        }

        public async Task<DashboardDto> GetDashboardDataAsync(int userId, int userRole, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var monthStart = new DateTime(now.Year, now.Month, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);
            var today = now.Date;

            var dashboard = new DashboardDto();

            // Get all users
            var allUsers = await _userRepository.GetAllAsync(cancellationToken);
            var employees = allUsers.Where(u => u.UserRole == Role.Employee).ToList();

            // Get all leaves with related entities
            var allLeaves = await _context.Leaves
                .Include(l => l.Employee)
                .Include(l => l.LeaveBalance)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
            
            // Get all holidays
            var allHolidays = await _holidayRepository.GetAll(null, null) ?? new List<Holiday>();
            
            // Get all announcements
            var allAnnouncements = await _announcementRepository.GetAllAsync(cancellationToken) ?? new List<Announcement>();

            if (userRole == (int)Role.Admin)
            {
                // Admin Dashboard - Show all employee data
                dashboard.TotalEmployees = employees.Count;
                dashboard.ActiveEmployees = employees.Count(e => e.IsActive);
                dashboard.InactiveEmployees = employees.Count(e => !e.IsActive);

                // Leave statistics (all employees)
                dashboard.TotalLeaves = allLeaves.Count();
                dashboard.PendingLeaves = allLeaves.Count(l => l.Status == LeaveStatus.Pending);
                dashboard.ApprovedLeaves = allLeaves.Count(l => l.Status == LeaveStatus.Approved);
                dashboard.RejectedLeaves = allLeaves.Count(l => l.Status == LeaveStatus.Rejected);
                dashboard.UpcomingLeaves = allLeaves.Count(l => 
                    l.Status == LeaveStatus.Approved && l.StartDate > now);

                // Employee summaries
                dashboard.EmployeeSummaries = employees.Select(emp => new EmployeeSummaryDto
                {
                    UserId = emp.Id,
                    Name = emp.Name,
                    Email = emp.Email,
                    Department = emp.Department?.Name,
                    IsActive = emp.IsActive,
                    TotalHours = 0, // Work records are in localStorage, so 0 for now
                    AttendanceDays = 0, // Work records are in localStorage
                    PendingLeaves = allLeaves.Count(l => l.EmployeeId == emp.Id && l.Status == LeaveStatus.Pending),
                    ApprovedLeaves = allLeaves.Count(l => l.EmployeeId == emp.Id && l.Status == LeaveStatus.Approved),
                }).ToList();

                // Calculate total work hours (placeholder - work records are in localStorage)
                dashboard.TotalWorkHours = 0;
                dashboard.AverageHoursPerDay = 0;
                dashboard.WorkingDays = 0;
                dashboard.AttendanceDays = 0;
            }
            else
            {
                // Employee Dashboard - Show only their data
                var currentUser = await _userRepository.GetByIdAsync(userId, cancellationToken);
                if (currentUser == null)
                {
                    return dashboard;
                }

                dashboard.TotalEmployees = 1;
                dashboard.ActiveEmployees = currentUser.IsActive ? 1 : 0;
                dashboard.InactiveEmployees = currentUser.IsActive ? 0 : 1;

                // Employee's leaves
                var userLeaves = allLeaves.Where(l => l.EmployeeId == userId).ToList();
                dashboard.TotalLeaves = userLeaves.Count;
                dashboard.PendingLeaves = userLeaves.Count(l => l.Status == LeaveStatus.Pending);
                dashboard.ApprovedLeaves = userLeaves.Count(l => l.Status == LeaveStatus.Approved);
                dashboard.RejectedLeaves = userLeaves.Count(l => l.Status == LeaveStatus.Rejected);
                dashboard.UpcomingLeaves = userLeaves.Count(l => 
                    l.Status == LeaveStatus.Approved && l.StartDate > now);

                // Employee-specific data
                var monthLeaves = userLeaves.Where(l => 
                    l.Status == LeaveStatus.Approved &&
                    (l.StartDate.Date >= monthStart.Date && l.StartDate.Date <= monthEnd.Date ||
                     l.EndDate.Date >= monthStart.Date && l.EndDate.Date <= monthEnd.Date)).ToList();

                var leaveDaysThisMonth = monthLeaves.Sum(l => l.NumberOfDays);

                dashboard.EmployeeData = new EmployeeDashboardDto
                {
                    UserId = currentUser.Id,
                    Name = currentUser.Name,
                    TodayHours = 0, // Work records are in localStorage
                    MonthHours = 0, // Work records are in localStorage
                    AverageHoursPerDay = 0, // Work records are in localStorage
                    AttendanceDays = 0, // Work records are in localStorage
                    PendingLeaves = dashboard.PendingLeaves,
                    UpcomingLeaves = dashboard.UpcomingLeaves,
                    LeaveDaysThisMonth = leaveDaysThisMonth,
                };

                dashboard.TotalWorkHours = 0;
                dashboard.AverageHoursPerDay = 0;
                dashboard.WorkingDays = 0;
                dashboard.AttendanceDays = 0;
            }

            // Upcoming holidays (next 30 days)
            var upcomingHolidays = allHolidays
                .Where(h => h != null && h.IsActive && h.Date >= today && h.Date <= today.AddDays(30))
                .OrderBy(h => h.Date)
                .Take(5)
                .Select(h => new HolidayDto
                {
                    Id = h.Id,
                    Name = h.Name ?? string.Empty,
                    Date = h.Date,
                    Description = h.Description,
                    IsActive = h.IsActive,
                    CreatedAt = h.CreatedAt,
                })
                .ToList();

            dashboard.UpcomingHolidays = upcomingHolidays;

            // Recent announcements (last 2, filtered by target audience)
            var targetAudience = userRole == (int)Role.Admin ? "admin" : 
                                userRole == (int)Role.Employee ? "employee" : "all";

            var recentAnnouncements = allAnnouncements
                .Where(a => a != null && a.IsActive && 
                    (a.TargetAudience == "all" || a.TargetAudience == targetAudience))
                .OrderByDescending(a => a.CreatedAt)
                .Take(2)
                .Select(a => new AnnouncementDto
                {
                    Id = a.Id,
                    Title = a.Title ?? string.Empty,
                    Content = a.Content ?? string.Empty,
                    AuthorId = a.AuthorId,
                    AuthorName = a.AuthorName ?? string.Empty,
                    Priority = a.Priority ?? "medium",
                    IsActive = a.IsActive,
                    TargetAudience = a.TargetAudience ?? "all",
                    CreatedAt = a.CreatedAt,
                    UpdatedAt = a.UpdatedAt,
                })
                .ToList();

            dashboard.RecentAnnouncements = recentAnnouncements;

            return dashboard;
        }
    }
}
