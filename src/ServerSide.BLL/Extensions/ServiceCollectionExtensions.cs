using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServerSide.BLL.Interface;
using ServerSide.BLL.Services;
using ServerSide.DAL;
using ServerSide.DAL.Data;
using ServerSide.DAL.Interface;
using ServerSide.DAL.Repository;

namespace ServerSide.BLL.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services, IConfiguration configuration)
        {
            // Register Data Access Layer dependencies
            services.AddDbContextPool<AppDbContext>(options =>
                options
                    .UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
                    .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));

            // Register DAL repositories
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IGenderRepository, GenderRepository>();
            services.AddScoped<IWorkdayRepository, WorkdayRepository>();
            services.AddScoped<IHolidayRepository, HolidayRepository>();
            services.AddScoped<IAnnouncementRepository, AnnouncementRepository>();
            services.AddScoped<ITaskRepository, TaskRepository>();
            services.AddScoped<IBookmarkRepository, BookmarkRepository>();
            services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            services.AddScoped<ILeaveRepository, LeaveRepository>();
            services.AddScoped<IUserLeaveBalanceRepository, UserLeaveBalanceRepository>();
            services.AddScoped<ILeaveBalanceRepository, LeaveBalanceRepository>();
            services.AddScoped<IAttendanceRepository, AttendanceRepository>();
            services.AddScoped<IWorkSheetRepository, WorkSheetRepository>();
            services.AddScoped<IPerformanceReviewRepository, PerformanceReviewRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();
            services.AddScoped<IOvertimeRepository, OvertimeRepository>();
            services.AddScoped<IMessageRepository, MessageRepository>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Register BLL services
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IGenderService, GenderService>();
            services.AddScoped<IWorkDayService, WorkdayService>();
            services.AddScoped<IHolydayService, HolidayService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<ILeaveService, LeaveService>();
            services.AddScoped<ILeaveBalanceService, LeaveBalanceService>();
            services.AddScoped<IAnnouncementService, AnnouncementService>();
            services.AddScoped<ITaskService, TaskService>();
            services.AddScoped<IBookmarkService, BookmarkService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IAIAnalysisService, AIAnalysisService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IAttendanceService, AttendanceService>();
            services.AddScoped<IWorkSheetService, WorkSheetService>();
            services.AddScoped<IPerformanceReviewService, PerformanceReviewService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IOvertimeService, OvertimeService>();
            services.AddScoped<IMessageService, MessageService>();

            return services;
        }
    }
}


