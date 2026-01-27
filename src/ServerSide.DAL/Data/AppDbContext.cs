using ServerSide.DAL.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;


namespace ServerSide.DAL.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
        public DbSet<User> Users => Set<User>();
        public DbSet<Gender> Genders => Set<Gender>();
        public DbSet<WorkDay> WorkDays => Set<WorkDay>();
        public DbSet<Holiday> Holidays => Set<Holiday>();
        public DbSet<Announcement> Announcements => Set<Announcement>();
        public DbSet<TaskItem> Tasks => Set<TaskItem>();
        public DbSet<Bookmark> Bookmarks => Set<Bookmark>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Leave> Leaves => Set<Leave>();
        public DbSet<UserLeaveBalance> UserLeaveBalances => Set<UserLeaveBalance>();
        public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
           

            // ===== USER CONFIGURATION =====

            // Unique index on Email (already exists, but ensuring it's there)
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
            
            // Precision for Salary
            modelBuilder.Entity<User>()
                .Property(u => u.Salary)
                .HasPrecision(18, 2);
            
            // Index on GenderId (foreign key)
            modelBuilder.Entity<User>()
                .HasIndex(u => u.GenderId);
            
            // Index on DepartmentId (foreign key)
            modelBuilder.Entity<User>()
                .HasIndex(u => u.DepartmentId);
            
            // Index on IsActive (common filter)
            modelBuilder.Entity<User>()
                .HasIndex(u => u.IsActive);
            
            // Index on UserRole (common filter for role-based queries)
            modelBuilder.Entity<User>()
                .HasIndex(u => u.UserRole);
            
            // Composite index for Department + IsActive (common query pattern)
            modelBuilder.Entity<User>()
                .HasIndex(u => new { u.DepartmentId, u.IsActive });
            
            // Composite index for Role + IsActive (common query pattern)
            modelBuilder.Entity<User>()
                .HasIndex(u => new { u.UserRole, u.IsActive });
            
            // Index on CreatedAt (for date-based queries and sorting)
            modelBuilder.Entity<User>()
                .HasIndex(u => u.CreatedAt);
            
            // ===== GENDER CONFIGURATION =====
            
            // Unique index on Name
            modelBuilder.Entity<Gender>()
                .HasIndex(g => g.Name)
                .IsUnique();
            
            // Index on IsActive
            modelBuilder.Entity<Gender>()
                .HasIndex(g => g.IsActive);
            
            // ===== DEPARTMENT CONFIGURATION =====
            
            // Index on ManagerId (foreign key)
            modelBuilder.Entity<Department>()
                .HasIndex(d => d.ManagerId);
            
            // Index on IsActive
            modelBuilder.Entity<Department>()
                .HasIndex(d => d.IsActive);
            
            // Index on Name (for searches and sorting)
            modelBuilder.Entity<Department>()
                .HasIndex(d => d.Name);
            
            // Composite index for IsActive + Name (common query pattern)
            modelBuilder.Entity<Department>()
                .HasIndex(d => new { d.IsActive, d.Name });


            // ====== LEAVE CONFIGURATION =====

            // Index on EmployeeId (foreign key)
            modelBuilder.Entity<Leave>()
                .HasIndex(l => l.EmployeeId);

            // Index on LeaveBalanceId
            modelBuilder.Entity<Leave>()
                .HasIndex(l => l.LeaveBalanceId);

            // Index on Status
            modelBuilder.Entity<Leave>()
                .HasIndex(l => l.Status);

            // Index on StartDate and EndDate for date range queries
            modelBuilder.Entity<Leave>()
                .HasIndex(l => l.StartDate);

            modelBuilder.Entity<Leave>()
                .HasIndex(l => l.EndDate);

            // Composite index for Employee + Status (common query pattern)
            modelBuilder.Entity<Leave>()
                .HasIndex(l => new { l.EmployeeId, l.Status });

            // ====== USER LEAVE BALANCE CONFIGURATION =====

            // Unique index on UserId + LeaveBalanceId (one balance per user per leave balance)
            modelBuilder.Entity<UserLeaveBalance>()
                .HasIndex(ulb => new { ulb.UserId, ulb.LeaveBalanceId })
                .IsUnique();

            // Index on UserId
            modelBuilder.Entity<UserLeaveBalance>()
                .HasIndex(ulb => ulb.UserId);


            // ===== WORKDAY CONFIGURATION =====

            // Index on Name
            modelBuilder.Entity<WorkDay>()
                .HasIndex(w => w.Name);
            
            // Index on IsActive
            modelBuilder.Entity<WorkDay>()
                .HasIndex(w => w.IsActive);
            
            // ===== HOLIDAY CONFIGURATION =====
            
            // Index on Date (for date-based queries)
            modelBuilder.Entity<Holiday>()
                .HasIndex(h => h.Date);
            
            // Index on IsActive
            modelBuilder.Entity<Holiday>()
                .HasIndex(h => h.IsActive);
            
            // Composite index for Date + IsActive (common query pattern)
            modelBuilder.Entity<Holiday>()
                .HasIndex(h => new { h.Date, h.IsActive });
            
            // Index on CreatedAt
            modelBuilder.Entity<Holiday>()
                .HasIndex(h => h.CreatedAt);
            
            // ===== RELATIONSHIPS =====
            
            // User-Gender Relationship
            modelBuilder.Entity<User>()
                .HasOne(u => u.Gender)
                .WithMany()
                .HasForeignKey(u => u.GenderId)
                .OnDelete(DeleteBehavior.Restrict);

            // Department-User (Manager) Relationship
            modelBuilder.Entity<Department>()
                .HasOne(d => d.Manager)
                .WithMany()
                .HasForeignKey(d => d.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            // User-Department (Employees) Relationship
            modelBuilder.Entity<User>()
                .HasOne(u => u.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(u => u.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);

            // Leave-User (Employee) Relationship
            modelBuilder.Entity<Leave>()
                .HasOne(l => l.Employee)
                .WithMany()
                .HasForeignKey(l => l.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Leave-User (Approver) Relationship
            modelBuilder.Entity<Leave>()
                .HasOne(l => l.Approver)
                .WithMany()
                .HasForeignKey(l => l.ApprovedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Leave-LeaveBalance Relationship
            modelBuilder.Entity<Leave>()
                .HasOne(l => l.LeaveBalance)
                .WithMany()
                .HasForeignKey(l => l.LeaveBalanceId)
                .OnDelete(DeleteBehavior.Restrict);

            // UserLeaveBalance-User Relationship
            modelBuilder.Entity<UserLeaveBalance>()
                .HasOne(ulb => ulb.User)
                .WithMany()
                .HasForeignKey(ulb => ulb.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ====== LEAVE BALANCE CONFIGURATION =====

            // Index on UserId (foreign key)
            modelBuilder.Entity<LeaveBalance>()
                .HasIndex(lb => lb.UserId);

            // Index on Name (for searches and sorting)
            modelBuilder.Entity<LeaveBalance>()
                .HasIndex(lb => lb.Name);

            // LeaveBalance-User Relationship
            modelBuilder.Entity<LeaveBalance>()
                .HasOne(lb => lb.User)
                .WithMany()
                .HasForeignKey(lb => lb.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

