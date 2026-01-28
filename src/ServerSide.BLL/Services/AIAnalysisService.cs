using Microsoft.EntityFrameworkCore;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Data;
using ServerSide.DAL.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Services
{
    public class AIAnalysisService : IAIAnalysisService
    {
        private readonly AppDbContext _context;

        public AIAnalysisService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<AIAnalysisDto> GetCompleteAnalysisAsync(int userId, int userRole, CancellationToken cancellationToken = default)
        {
            var analysis = new AIAnalysisDto();

            // Load all data with includes
            var users = await _context.Users
                .Include(u => u.Department)
                .Include(u => u.Gender)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            var leaves = await _context.Leaves
                .Include(l => l.Employee)
                .ThenInclude(e => e!.Department)
                .Include(l => l.LeaveBalance)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            var attendances = await _context.Attendances
                .Include(a => a.Employee)
                .ThenInclude(e => e!.Department)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            var tasks = await _context.Tasks
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            var departments = await _context.Departments
                .Include(d => d.Manager)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            var performanceReviews = await _context.PerformanceReviews
                .Include(pr => pr.Employee)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            // Build analysis
            analysis.OverallInsights = BuildOverallInsights(users, departments, leaves);
            analysis.EmployeeAnalytics = BuildEmployeeAnalytics(users, performanceReviews, attendances);
            analysis.LeaveAnalytics = BuildLeaveAnalytics(leaves);
            analysis.AttendanceAnalytics = BuildAttendanceAnalytics(attendances, users);
            analysis.DepartmentAnalytics = BuildDepartmentAnalytics(departments, users, tasks, leaves, attendances);
            analysis.PredictiveInsights = BuildPredictiveInsights(leaves, attendances);
            analysis.Recommendations = BuildRecommendations(users, leaves, attendances, departments);
            analysis.TrendAnalysis = BuildTrendAnalysis(users, leaves, attendances, tasks);

            return analysis;
        }

        public async Task<AIAnalysisDto> GetAnalysisByCategoryAsync(string category, int userId, int userRole, CancellationToken cancellationToken = default)
        {
            var completeAnalysis = await GetCompleteAnalysisAsync(userId, userRole, cancellationToken);
            
            // Return filtered analysis based on category
            var filtered = new AIAnalysisDto
            {
                OverallInsights = completeAnalysis.OverallInsights
            };

            switch (category.ToLower())
            {
                case "employee":
                    filtered.EmployeeAnalytics = completeAnalysis.EmployeeAnalytics;
                    break;
                case "leave":
                    filtered.LeaveAnalytics = completeAnalysis.LeaveAnalytics;
                    break;
                case "attendance":
                    filtered.AttendanceAnalytics = completeAnalysis.AttendanceAnalytics;
                    break;
                case "department":
                    filtered.DepartmentAnalytics = completeAnalysis.DepartmentAnalytics;
                    break;
                case "predictive":
                    filtered.PredictiveInsights = completeAnalysis.PredictiveInsights;
                    break;
                case "recommendations":
                    filtered.Recommendations = completeAnalysis.Recommendations;
                    break;
                case "trends":
                    filtered.TrendAnalysis = completeAnalysis.TrendAnalysis;
                    break;
            }

            return filtered;
        }

        private OverallInsightsDto BuildOverallInsights(List<User> users, List<Department> departments, List<Leave> leaves)
        {
            var employees = users.Where(u => u.UserRole == Role.Employee).ToList();
            var activeEmployees = employees.Where(e => e.IsActive).ToList();
            var inactiveEmployees = employees.Where(e => !e.IsActive).ToList();

            var insights = new OverallInsightsDto
            {
                TotalEmployees = employees.Count,
                ActiveEmployees = activeEmployees.Count,
                InactiveEmployees = inactiveEmployees.Count,
                TotalDepartments = departments.Count,
            };

            // Calculate retention rate
            if (employees.Count > 0)
            {
                var totalHired = employees.Count;
                var stillActive = activeEmployees.Count;
                insights.EmployeeRetentionRate = (double)stillActive / totalHired * 100;
            }

            // Calculate average tenure
            var employeesWithHireDate = employees.Where(e => e.HireDate.HasValue).ToList();
            if (employeesWithHireDate.Any())
            {
                var now = DateTime.UtcNow;
                var totalMonths = employeesWithHireDate.Sum(e => 
                    (now - e.HireDate!.Value).TotalDays / 30.0);
                insights.AverageTenureMonths = totalMonths / employeesWithHireDate.Count;
            }

            // Find most/least populated departments
            var deptCounts = employees
                .Where(e => e.Department != null)
                .GroupBy(e => e.Department!.Name)
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();

            if (deptCounts.Any())
            {
                insights.MostPopulatedDepartment = deptCounts.First().Name;
                insights.LeastPopulatedDepartment = deptCounts.Last().Name;
            }

            // Generate key insights
            insights.KeyInsights = GenerateKeyInsights(employees, leaves, departments);

            return insights;
        }

        private List<KeyInsightDto> GenerateKeyInsights(List<User> employees, List<Leave> leaves, List<Department> departments)
        {
            var insights = new List<KeyInsightDto>();

            // Retention insight
            var retentionRate = employees.Count > 0 
                ? (double)employees.Count(e => e.IsActive) / employees.Count * 100 
                : 0;
            
            if (retentionRate > 90)
            {
                insights.Add(new KeyInsightDto
                {
                    Title = "Excellent Employee Retention",
                    Description = $"Your organization maintains a {retentionRate:F1}% retention rate, indicating strong employee satisfaction.",
                    Type = "positive",
                    Value = retentionRate,
                    Unit = "%"
                });
            }
            else if (retentionRate < 70)
            {
                insights.Add(new KeyInsightDto
                {
                    Title = "Low Retention Rate Detected",
                    Description = $"Retention rate is {retentionRate:F1}%. Consider reviewing employee satisfaction and engagement strategies.",
                    Type = "warning",
                    Value = retentionRate,
                    Unit = "%"
                });
            }

            // Leave approval rate
            if (leaves.Any())
            {
                var approvalRate = (double)leaves.Count(l => l.Status == LeaveStatus.Approved) / leaves.Count * 100;
                insights.Add(new KeyInsightDto
                {
                    Title = "Leave Approval Rate",
                    Description = $"{approvalRate:F1}% of leave requests are approved.",
                    Type = "info",
                    Value = approvalRate,
                    Unit = "%"
                });
            }

            // Department distribution
            if (departments.Any() && employees.Any())
            {
                var avgEmployeesPerDept = (double)employees.Count / departments.Count;
                insights.Add(new KeyInsightDto
                {
                    Title = "Department Distribution",
                    Description = $"Average of {avgEmployeesPerDept:F1} employees per department across {departments.Count} departments.",
                    Type = "info",
                    Value = avgEmployeesPerDept,
                    Unit = "employees"
                });
            }

            return insights;
        }

        private EmployeeAnalyticsDto BuildEmployeeAnalytics(List<User> users, List<PerformanceReview> reviews, List<Attendance> attendances)
        {
            var employees = users.Where(u => u.UserRole == Role.Employee).ToList();
            var analytics = new EmployeeAnalyticsDto();

            // Gender distribution
            analytics.GenderDistribution = new GenderDistributionDto
            {
                Male = employees.Count(e => e.Gender?.Name?.ToLower().Contains("male") == true),
                Female = employees.Count(e => e.Gender?.Name?.ToLower().Contains("female") == true),
                Other = employees.Count(e => e.Gender != null && 
                    !e.Gender.Name!.ToLower().Contains("male") && 
                    !e.Gender.Name.ToLower().Contains("female")),
                Unknown = employees.Count(e => e.Gender == null)
            };

            // Employment type distribution
            analytics.EmploymentTypeDistribution = new EmploymentTypeDistributionDto
            {
                FullTime = employees.Count(e => e.EmploymentType == EmploymentType.FullTime),
                PartTime = employees.Count(e => e.EmploymentType == EmploymentType.PartTime),
                Contract = employees.Count(e => e.EmploymentType == EmploymentType.Contract),
                Intern = employees.Count(e => e.EmploymentType == EmploymentType.Intern)
            };

            // Department distribution
            var deptGroups = employees
                .Where(e => e.Department != null)
                .GroupBy(e => e.Department!.Name)
                .Select(g => new DepartmentCountDto
                {
                    DepartmentName = g.Key ?? "Unknown",
                    EmployeeCount = g.Count(),
                    Percentage = (double)g.Count() / employees.Count * 100
                })
                .OrderByDescending(d => d.EmployeeCount)
                .ToList();

            analytics.DepartmentDistribution.Departments = deptGroups;

            // Top performers (based on performance reviews and attendance)
            analytics.TopPerformers = CalculateTopPerformers(employees, reviews, attendances);

            // Employees at risk
            analytics.EmployeesAtRisk = CalculateEmployeesAtRisk(employees, reviews, attendances);

            // Salary analytics
            analytics.SalaryAnalytics = CalculateSalaryAnalytics(employees);

            return analytics;
        }

        private List<TopPerformerDto> CalculateTopPerformers(List<User> employees, List<PerformanceReview> reviews, List<Attendance> attendances)
        {
            var performers = new List<TopPerformerDto>();

            foreach (var emp in employees.Where(e => e.IsActive))
            {
                var empReviews = reviews.Where(r => r.EmployeeId == emp.Id).ToList();
                var empAttendances = attendances.Where(a => a.EmployeeId == emp.Id).ToList();

                double score = 0;
                var reasons = new List<string>();

                // Performance review score
                if (empReviews.Any())
                {
                    var avgRating = empReviews.Where(r => r.OverallRating.HasValue).Average(r => (double)r.OverallRating!.Value);
                    score += avgRating * 0.4;
                    if (avgRating >= 4.0)
                        reasons.Add("High performance ratings");
                }

                // Attendance score
                if (empAttendances.Any())
                {
                    var attendanceRate = (double)empAttendances.Count(a => a.Status == AttendanceStatus.Present) / empAttendances.Count * 100;
                    score += (attendanceRate / 100) * 0.3;
                    if (attendanceRate >= 95)
                        reasons.Add("Excellent attendance");
                }

                // Tenure bonus
                if (emp.HireDate.HasValue)
                {
                    var tenureMonths = (DateTime.UtcNow - emp.HireDate.Value).TotalDays / 30;
                    if (tenureMonths > 12)
                    {
                        score += 0.3;
                        reasons.Add($"Long tenure ({tenureMonths:F0} months)");
                    }
                }

                if (score > 0.7)
                {
                    performers.Add(new TopPerformerDto
                    {
                        EmployeeId = emp.Id,
                        Name = emp.Name ?? "Unknown",
                        Department = emp.Department?.Name ?? "N/A",
                        PerformanceScore = score,
                        Reason = string.Join(", ", reasons)
                    });
                }
            }

            return performers.OrderByDescending(p => p.PerformanceScore).Take(10).ToList();
        }

        private List<EmployeeAtRiskDto> CalculateEmployeesAtRisk(List<User> employees, List<PerformanceReview> reviews, List<Attendance> attendances)
        {
            var atRisk = new List<EmployeeAtRiskDto>();

            foreach (var emp in employees.Where(e => e.IsActive))
            {
                var empAttendances = attendances.Where(a => a.EmployeeId == emp.Id).ToList();
                var empReviews = reviews.Where(r => r.EmployeeId == emp.Id).OrderByDescending(r => r.ReviewDate).ToList();

                var riskReasons = new List<string>();
                string riskLevel = "low";

                // Check attendance
                if (empAttendances.Any())
                {
                    var lateCount = empAttendances.Count(a => a.Status == AttendanceStatus.Late);
                    var absentCount = empAttendances.Count(a => a.Status == AttendanceStatus.Absent);
                    var attendanceRate = (double)empAttendances.Count(a => a.Status == AttendanceStatus.Present) / empAttendances.Count * 100;

                    if (attendanceRate < 80)
                    {
                        riskReasons.Add($"Low attendance rate ({attendanceRate:F1}%)");
                        riskLevel = "high";
                    }
                    else if (lateCount > empAttendances.Count * 0.2)
                    {
                        riskReasons.Add($"Frequent late arrivals ({lateCount} times)");
                        riskLevel = "medium";
                    }
                }

                // Check performance reviews
                if (empReviews.Any())
                {
                    var latestReview = empReviews.First();
                    if (latestReview.OverallRating.HasValue && latestReview.OverallRating.Value < 2.5m)
                    {
                        riskReasons.Add($"Low performance rating ({latestReview.OverallRating.Value:F1})");
                        riskLevel = "high";
                    }
                }

                if (riskReasons.Any())
                {
                    atRisk.Add(new EmployeeAtRiskDto
                    {
                        EmployeeId = emp.Id,
                        Name = emp.Name ?? "Unknown",
                        Department = emp.Department?.Name ?? "N/A",
                        RiskReason = string.Join(", ", riskReasons),
                        RiskLevel = riskLevel
                    });
                }
            }

            return atRisk.OrderByDescending(e => e.RiskLevel == "high" ? 3 : e.RiskLevel == "medium" ? 2 : 1).Take(10).ToList();
        }

        private SalaryAnalyticsDto CalculateSalaryAnalytics(List<User> employees)
        {
            var employeesWithSalary = employees.Where(e => e.Salary.HasValue && e.Salary > 0).ToList();
            
            if (!employeesWithSalary.Any())
            {
                return new SalaryAnalyticsDto();
            }

            var salaries = employeesWithSalary.Select(e => e.Salary!.Value).OrderBy(s => s).ToList();
            var medianIndex = salaries.Count / 2;
            var median = salaries.Count % 2 == 0
                ? (salaries[medianIndex - 1] + salaries[medianIndex]) / 2
                : salaries[medianIndex];

            var analytics = new SalaryAnalyticsDto
            {
                AverageSalary = (decimal)salaries.Average(),
                MedianSalary = median,
                MinSalary = salaries.First(),
                MaxSalary = salaries.Last(),
                SalaryRange = salaries.Last() - salaries.First()
            };

            // Salary by department
            analytics.SalaryByDepartment = employeesWithSalary
                .Where(e => e.Department != null)
                .GroupBy(e => e.Department!.Name)
                .Select(g => new SalaryByDepartmentDto
                {
                    DepartmentName = g.Key ?? "Unknown",
                    AverageSalary = (decimal)g.Average(e => e.Salary!.Value),
                    EmployeeCount = g.Count()
                })
                .OrderByDescending(s => s.AverageSalary)
                .ToList();

            return analytics;
        }

        private LeaveAnalyticsDto BuildLeaveAnalytics(List<Leave> leaves)
        {
            var analytics = new LeaveAnalyticsDto
            {
                TotalLeaveRequests = leaves.Count,
                PendingRequests = leaves.Count(l => l.Status == LeaveStatus.Pending),
                ApprovedRequests = leaves.Count(l => l.Status == LeaveStatus.Approved),
                RejectedRequests = leaves.Count(l => l.Status == LeaveStatus.Rejected)
            };

            if (leaves.Any())
            {
                analytics.ApprovalRate = (double)analytics.ApprovedRequests / leaves.Count * 100;
                analytics.AverageLeaveDays = leaves.Average(l => l.NumberOfDays);
            }

            // Monthly trends (last 6 months)
            var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
            var recentLeaves = leaves.Where(l => l.StartDate >= sixMonthsAgo).ToList();

            analytics.MonthlyTrends = recentLeaves
                .GroupBy(l => new { l.StartDate.Year, l.StartDate.Month })
                .Select(g => new LeaveTrendDto
                {
                    Month = $"{g.Key.Year}-{g.Key.Month:D2}",
                    Pending = g.Count(l => l.Status == LeaveStatus.Pending),
                    Approved = g.Count(l => l.Status == LeaveStatus.Approved),
                    Rejected = g.Count(l => l.Status == LeaveStatus.Rejected),
                    Total = g.Count()
                })
                .OrderBy(t => t.Month)
                .ToList();

            // Leave by department
            analytics.LeaveByDepartment = leaves
                .Where(l => l.Employee?.Department != null)
                .GroupBy(l => l.Employee!.Department!.Name)
                .Select(g => new LeaveByDepartmentDto
                {
                    DepartmentName = g.Key ?? "Unknown",
                    TotalLeaves = g.Count(),
                    AverageDaysPerEmployee = g.GroupBy(l => l.EmployeeId).Any()
                        ? g.Average(l => l.NumberOfDays)
                        : 0
                })
                .OrderByDescending(l => l.TotalLeaves)
                .ToList();

            // Leave by type
            var totalLeaves = leaves.Count;
            analytics.LeaveByType = leaves
                .Where(l => l.LeaveBalance != null)
                .GroupBy(l => l.LeaveBalance!.Name)
                .Select(g => new LeaveByTypeDto
                {
                    LeaveTypeName = g.Key ?? "Unknown",
                    Count = g.Count(),
                    Percentage = totalLeaves > 0 ? (double)g.Count() / totalLeaves * 100 : 0
                })
                .OrderByDescending(l => l.Count)
                .ToList();

            // Peak leave period
            var peakMonth = recentLeaves
                .GroupBy(l => new { l.StartDate.Year, l.StartDate.Month })
                .OrderByDescending(g => g.Count())
                .FirstOrDefault();

            if (peakMonth != null)
            {
                analytics.PeakLeavePeriod = new PeakLeavePeriodDto
                {
                    Month = $"{peakMonth.Key.Year}-{peakMonth.Key.Month:D2}",
                    LeaveCount = peakMonth.Count(),
                    Reason = "Highest leave requests in this period"
                };
            }

            return analytics;
        }

        private AttendanceAnalyticsDto BuildAttendanceAnalytics(List<Attendance> attendances, List<User> users)
        {
            var analytics = new AttendanceAnalyticsDto
            {
                TotalAttendanceRecords = attendances.Count
            };

            if (attendances.Any())
            {
                var presentCount = attendances.Count(a => a.Status == AttendanceStatus.Present);
                analytics.AverageAttendanceRate = (double)presentCount / attendances.Count * 100;

                var workHours = attendances
                    .Where(a => a.TotalWorkHours.HasValue)
                    .Select(a => a.TotalWorkHours!.Value.TotalHours)
                    .ToList();

                if (workHours.Any())
                {
                    analytics.AverageWorkHours = workHours.Average();
                }
            }

            // Daily trends (last 30 days)
            var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
            var recentAttendances = attendances.Where(a => a.ClockInTime >= thirtyDaysAgo).ToList();

            analytics.DailyTrends = recentAttendances
                .GroupBy(a => a.ClockInTime.Date)
                .Select(g => new AttendanceTrendDto
                {
                    Date = g.Key,
                    PresentCount = g.Count(a => a.Status == AttendanceStatus.Present),
                    AbsentCount = g.Count(a => a.Status == AttendanceStatus.Absent),
                    LateCount = g.Count(a => a.Status == AttendanceStatus.Late),
                    AverageHours = g.Where(a => a.TotalWorkHours.HasValue)
                        .Select(a => a.TotalWorkHours!.Value.TotalHours)
                        .DefaultIfEmpty(0)
                        .Average()
                })
                .OrderBy(t => t.Date)
                .ToList();

            // Attendance by department
            var employees = users.Where(u => u.UserRole == Role.Employee).ToList();
            analytics.AttendanceByDepartment = employees
                .Where(e => e.Department != null)
                .Select(e => new
                {
                    Department = e.Department!.Name,
                    EmployeeId = e.Id,
                    Attendances = attendances.Where(a => a.EmployeeId == e.Id).ToList()
                })
                .GroupBy(x => x.Department)
                .Select(g => new AttendanceByDepartmentDto
                {
                    DepartmentName = g.Key ?? "Unknown",
                    EmployeeCount = g.Count(),
                    AttendanceRate = g.SelectMany(x => x.Attendances).Any()
                        ? (double)g.SelectMany(x => x.Attendances).Count(a => a.Status == AttendanceStatus.Present) /
                          g.SelectMany(x => x.Attendances).Count() * 100
                        : 0,
                    AverageHours = g.SelectMany(x => x.Attendances)
                        .Where(a => a.TotalWorkHours.HasValue)
                        .Select(a => a.TotalWorkHours!.Value.TotalHours)
                        .DefaultIfEmpty(0)
                        .Average()
                })
                .ToList();

            // Late arrival analysis
            var lateAttendances = attendances.Where(a => a.Status == AttendanceStatus.Late).ToList();
            analytics.LateArrivalAnalysis = new LateArrivalAnalysisDto
            {
                TotalLateArrivals = lateAttendances.Count,
                LateArrivalRate = attendances.Any() ? (double)lateAttendances.Count / attendances.Count * 100 : 0,
                TopLateArrivers = lateAttendances
                    .GroupBy(a => a.EmployeeId)
                    .Select(g => new EmployeeLateCountDto
                    {
                        EmployeeId = g.Key,
                        Name = users.FirstOrDefault(u => u.Id == g.Key)?.Name ?? "Unknown",
                        LateCount = g.Count()
                    })
                    .OrderByDescending(e => e.LateCount)
                    .Take(10)
                    .ToList()
            };

            // Work location distribution
            var locationGroups = attendances
                .Where(a => !string.IsNullOrEmpty(a.WorkLocation))
                .GroupBy(a => a.WorkLocation!.ToLower())
                .ToList();

            analytics.WorkLocationDistribution = new WorkLocationDistributionDto
            {
                OfficeCount = locationGroups.FirstOrDefault(g => g.Key.Contains("office"))?.Count() ?? 0,
                RemoteCount = locationGroups.FirstOrDefault(g => g.Key.Contains("remote"))?.Count() ?? 0,
                OnSiteCount = locationGroups.FirstOrDefault(g => g.Key.Contains("site"))?.Count() ?? 0,
                RemoteWorkPercentage = attendances.Any()
                    ? (double)(locationGroups.FirstOrDefault(g => g.Key.Contains("remote"))?.Count() ?? 0) / attendances.Count * 100
                    : 0
            };

            return analytics;
        }

        private DepartmentAnalyticsDto BuildDepartmentAnalytics(
            List<Department> departments, 
            List<User> users, 
            List<TaskItem> tasks, 
            List<Leave> leaves, 
            List<Attendance> attendances)
        {
            var analytics = new DepartmentAnalyticsDto();

            var employees = users.Where(u => u.UserRole == Role.Employee).ToList();

            // Department performance
            analytics.DepartmentPerformance = departments.Select(dept =>
            {
                var deptEmployees = employees.Where(e => e.DepartmentId == dept.Id).ToList();
                var deptLeaves = leaves.Where(l => deptEmployees.Any(e => e.Id == l.EmployeeId)).ToList();
                var deptAttendances = attendances.Where(a => deptEmployees.Any(e => e.Id == a.EmployeeId)).ToList();

                var attendanceRate = deptAttendances.Any()
                    ? (double)deptAttendances.Count(a => a.Status == AttendanceStatus.Present) / deptAttendances.Count * 100
                    : 0;

                var avgLeaveDays = deptLeaves.Any()
                    ? deptLeaves.Average(l => l.NumberOfDays)
                    : 0;

                // Performance score calculation
                double performanceScore = 0;
                if (attendanceRate > 0) performanceScore += attendanceRate / 100 * 0.5;
                if (avgLeaveDays < 10) performanceScore += 0.3; // Lower leave days = better
                if (deptEmployees.Any()) performanceScore += 0.2; // Has employees

                return new DepartmentPerformanceDto
                {
                    DepartmentName = dept.Name ?? "Unknown",
                    EmployeeCount = deptEmployees.Count,
                    AverageAttendanceRate = attendanceRate,
                    AverageLeaveDays = avgLeaveDays,
                    PerformanceScore = performanceScore
                };
            }).OrderByDescending(d => d.PerformanceScore).ToList();

            // Department workload
            analytics.DepartmentWorkload = departments.Select(dept =>
            {
                var deptEmployees = employees.Where(e => e.DepartmentId == dept.Id).ToList();
                var deptEmployeeIds = deptEmployees.Select(e => e.Id).ToList();
                var deptTasks = tasks.Where(t => deptEmployeeIds.Contains(t.UserId)).ToList();

                var completedTasks = deptTasks.Count(t => t.Status == "completed" || t.Status == "done");
                var pendingTasks = deptTasks.Count(t => t.Status == "pending" || t.Status == "in-progress");

                return new DepartmentWorkloadDto
                {
                    DepartmentName = dept.Name ?? "Unknown",
                    TotalTasks = deptTasks.Count,
                    CompletedTasks = completedTasks,
                    PendingTasks = pendingTasks,
                    CompletionRate = deptTasks.Any() ? (double)completedTasks / deptTasks.Count * 100 : 0
                };
            }).OrderByDescending(d => d.TotalTasks).ToList();

            return analytics;
        }

        private PredictiveInsightsDto BuildPredictiveInsights(List<Leave> leaves, List<Attendance> attendances)
        {
            var insights = new PredictiveInsightsDto();

            // Predict next month's leave requests
            var lastSixMonths = leaves
                .Where(l => l.StartDate >= DateTime.UtcNow.AddMonths(-6))
                .GroupBy(l => new { l.StartDate.Year, l.StartDate.Month })
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .OrderBy(x => x.Month.Year).ThenBy(x => x.Month.Month)
                .ToList();

            if (lastSixMonths.Count >= 3)
            {
                var recentCounts = lastSixMonths.TakeLast(3).Select(x => x.Count).ToList();
                var avgRecent = recentCounts.Average();
                var trend = recentCounts.Last() - recentCounts.First();

                var nextMonth = DateTime.UtcNow.AddMonths(1);
                var predictedCount = (int)Math.Max(0, avgRecent + (trend * 0.5));

                insights.ForecastLeave = new ForecastLeaveDto
                {
                    NextMonth = $"{nextMonth.Year}-{nextMonth.Month:D2}",
                    PredictedLeaveRequests = predictedCount,
                    Confidence = 75.0,
                    PeakWeek = "Week 2-3 typically see higher leave requests"
                };
            }

            // Predict attendance rate
            var recentAttendances = attendances
                .Where(a => a.ClockInTime >= DateTime.UtcNow.AddDays(-30))
                .ToList();

            if (recentAttendances.Any())
            {
                var currentRate = (double)recentAttendances.Count(a => a.Status == AttendanceStatus.Present) / recentAttendances.Count * 100;
                
                insights.ForecastAttendance = new ForecastAttendanceDto
                {
                    PredictedAttendanceRate = currentRate, // Assume stable
                    PredictedAverageHours = recentAttendances
                        .Where(a => a.TotalWorkHours.HasValue)
                        .Select(a => a.TotalWorkHours!.Value.TotalHours)
                        .DefaultIfEmpty(8)
                        .Average(),
                    Confidence = 80.0
                };
            }

            // General predictions
            insights.Predictions = new List<PredictionDto>
            {
                new PredictionDto
                {
                    Category = "Workload",
                    Prediction = "Expected moderate workload increase in next quarter",
                    Confidence = 65.0,
                    PredictedDate = DateTime.UtcNow.AddMonths(3)
                }
            };

            return insights;
        }

        private RecommendationsDto BuildRecommendations(
            List<User> users, 
            List<Leave> leaves, 
            List<Attendance> attendances, 
            List<Department> departments)
        {
            var recommendations = new RecommendationsDto();
            var employees = users.Where(u => u.UserRole == Role.Employee).ToList();

            // High leave rejection rate
            if (leaves.Any())
            {
                var rejectionRate = (double)leaves.Count(l => l.Status == LeaveStatus.Rejected) / leaves.Count * 100;
                if (rejectionRate > 30)
                {
                    recommendations.Recommendations.Add(new RecommendationDto
                    {
                        Title = "Review Leave Rejection Policy",
                        Description = $"Leave rejection rate is {rejectionRate:F1}%. Consider reviewing rejection reasons and improving communication.",
                        Category = "Leave Management",
                        Priority = "high",
                        Impact = "Improve employee satisfaction"
                    });
                }
            }

            // Low attendance rate
            if (attendances.Any())
            {
                var attendanceRate = (double)attendances.Count(a => a.Status == AttendanceStatus.Present) / attendances.Count * 100;
                if (attendanceRate < 85)
                {
                    recommendations.Recommendations.Add(new RecommendationDto
                    {
                        Title = "Address Attendance Issues",
                        Description = $"Overall attendance rate is {attendanceRate:F1}%. Investigate root causes and implement improvement strategies.",
                        Category = "Attendance",
                        Priority = "high",
                        Impact = "Increase productivity"
                    });
                }
            }

            // Department imbalance
            var deptCounts = employees
                .Where(e => e.Department != null)
                .GroupBy(e => e.Department!.Name)
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .ToList();

            if (deptCounts.Any())
            {
                var maxCount = deptCounts.Max(d => d.Count);
                var minCount = deptCounts.Min(d => d.Count);
                var imbalance = (double)(maxCount - minCount) / maxCount * 100;

                if (imbalance > 50)
                {
                    recommendations.Recommendations.Add(new RecommendationDto
                    {
                        Title = "Balance Department Sizes",
                        Description = $"Significant imbalance detected between departments. Consider redistributing resources.",
                        Category = "Organization",
                        Priority = "medium",
                        Impact = "Optimize resource allocation"
                    });
                }
            }

            // Action items
            var pendingLeaves = leaves.Count(l => l.Status == LeaveStatus.Pending);
            if (pendingLeaves > 10)
            {
                recommendations.ActionItems.Add(new ActionItemDto
                {
                    Action = "Review pending leave requests",
                    Department = "HR",
                    Priority = "high",
                    DueDate = DateTime.UtcNow.AddDays(3)
                });
            }

            return recommendations;
        }

        private TrendAnalysisDto BuildTrendAnalysis(
            List<User> users, 
            List<Leave> leaves, 
            List<Attendance> attendances, 
            List<TaskItem> tasks)
        {
            var trends = new TrendAnalysisDto();
            var employees = users.Where(u => u.UserRole == Role.Employee).ToList();

            // Employee trends (last 6 months)
            var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
            trends.EmployeeTrends = Enumerable.Range(0, 6)
                .Select(i =>
                {
                    var month = DateTime.UtcNow.AddMonths(-i);
                    var monthStart = new DateTime(month.Year, month.Month, 1);
                    var monthEnd = monthStart.AddMonths(1);
                    var hiredInMonth = employees.Count(e => e.HireDate >= monthStart && e.HireDate < monthEnd);
                    var previousMonth = month.AddMonths(-1);
                    var prevMonthStart = new DateTime(previousMonth.Year, previousMonth.Month, 1);
                    var prevMonthEnd = prevMonthStart.AddMonths(1);
                    var prevHired = employees.Count(e => e.HireDate >= prevMonthStart && e.HireDate < prevMonthEnd);

                    return new MonthlyTrendDto
                    {
                        Month = $"{month.Year}-{month.Month:D2}",
                        Value = hiredInMonth,
                        PreviousValue = prevHired,
                        ChangePercentage = prevHired > 0 ? ((hiredInMonth - prevHired) / (double)prevHired) * 100 : 0,
                        Trend = hiredInMonth > prevHired ? "up" : hiredInMonth < prevHired ? "down" : "stable"
                    };
                })
                .Reverse()
                .ToList();

            // Leave trends
            trends.LeaveTrends = leaves
                .Where(l => l.StartDate >= sixMonthsAgo)
                .GroupBy(l => new { l.StartDate.Year, l.StartDate.Month })
                .Select(g =>
                {
                    var month = $"{g.Key.Year}-{g.Key.Month:D2}";
                    var count = g.Count();
                    var prevMonth = g.Key.Month == 1 
                        ? leaves.Count(l => l.StartDate.Year == g.Key.Year - 1 && l.StartDate.Month == 12)
                        : leaves.Count(l => l.StartDate.Year == g.Key.Year && l.StartDate.Month == g.Key.Month - 1);

                    return new MonthlyTrendDto
                    {
                        Month = month,
                        Value = count,
                        PreviousValue = prevMonth,
                        ChangePercentage = prevMonth > 0 ? ((count - prevMonth) / (double)prevMonth) * 100 : 0,
                        Trend = count > prevMonth ? "up" : count < prevMonth ? "down" : "stable"
                    };
                })
                .OrderBy(t => t.Month)
                .ToList();

            // Attendance trends
            trends.AttendanceTrends = attendances
                .Where(a => a.ClockInTime >= sixMonthsAgo)
                .GroupBy(a => new { a.ClockInTime.Year, a.ClockInTime.Month })
                .Select(g =>
                {
                    var month = $"{g.Key.Year}-{g.Key.Month:D2}";
                    var rate = g.Any() 
                        ? (double)g.Count(a => a.Status == AttendanceStatus.Present) / g.Count() * 100 
                        : 0;

                    return new MonthlyTrendDto
                    {
                        Month = month,
                        Value = rate,
                        Trend = "stable"
                    };
                })
                .OrderBy(t => t.Month)
                .ToList();

            // Task trends
            trends.TaskTrends = tasks
                .Where(t => t.CreatedAt >= sixMonthsAgo)
                .GroupBy(t => new { t.CreatedAt.Year, t.CreatedAt.Month })
                .Select(g =>
                {
                    var month = $"{g.Key.Year}-{g.Key.Month:D2}";
                    var count = g.Count();

                    return new MonthlyTrendDto
                    {
                        Month = month,
                        Value = count,
                        Trend = "stable"
                    };
                })
                .OrderBy(t => t.Month)
                .ToList();

            return trends;
        }
    }
}
