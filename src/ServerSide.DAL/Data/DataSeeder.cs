using Microsoft.EntityFrameworkCore;
using ServerSide.DAL.Domain;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ServerSide.DAL.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Seed Genders
            if (!await context.Genders.AnyAsync())
            {
                var genders = new[]
                {
                    new Gender { Name = "Male", IsActive = true },
                    new Gender { Name = "Female", IsActive = true },
                    new Gender { Name = "Other", IsActive = true }
                };
                await context.Genders.AddRangeAsync(genders);
                await context.SaveChangesAsync();
            }

            // Seed Admin User (must be first for departments)
            var adminUser = await context.Users.FirstOrDefaultAsync(u => u.Email == "admin@staffedge.com");
            if (adminUser == null)
            {
                var maleGender = await context.Genders.FirstOrDefaultAsync(g => g.Name == "Male");
                adminUser = new User
                {
                    Name = "Admin User",
                    Email = "admin@staffedge.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    GenderId = maleGender?.Id,
                    UserRole = Role.Admin,
                    IsActive = true,
                    JobTitle = "System Administrator",
                    HireDate = DateTime.UtcNow.AddYears(-2),
                    Salary = 100000,
                    PhoneNumber = "+1234567890",
                    Address = "123 Admin Street, City",
                    CreatedAt = DateTime.UtcNow
                };
                await context.Users.AddAsync(adminUser);
                await context.SaveChangesAsync();
            }

            // Seed Departments
            if (!await context.Departments.AnyAsync())
            {
                var departments = new[]
                {
                    new Department
                    {
                        Name = "Engineering",
                        Description = "Software development and technical operations",
                        ManagerId = adminUser.Id,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new Department
                    {
                        Name = "Human Resources",
                        Description = "HR management and employee relations",
                        ManagerId = adminUser.Id,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new Department
                    {
                        Name = "Sales",
                        Description = "Sales and customer relations",
                        ManagerId = adminUser.Id,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new Department
                    {
                        Name = "Marketing",
                        Description = "Marketing and brand management",
                        ManagerId = adminUser.Id,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    }
                };
                await context.Departments.AddRangeAsync(departments);
                await context.SaveChangesAsync();
            }

            // Seed Employee Users
            var existingEmployees = await context.Users.CountAsync(u => u.UserRole == Role.Employee);
            if (existingEmployees < 10)
            {
                var genders = await context.Genders.ToListAsync();
                var departments = await context.Departments.ToListAsync();
                var maleGender = genders.FirstOrDefault(g => g.Name == "Male");
                var femaleGender = genders.FirstOrDefault(g => g.Name == "Female");

                var employees = new[]
                {
                    new User
                    {
                        Name = "John Smith",
                        Email = "john.smith@staffedge.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Employee@123"),
                        GenderId = maleGender?.Id,
                        UserRole = Role.Employee,
                        IsActive = true,
                        JobTitle = "Senior Software Engineer",
                        DepartmentId = departments.FirstOrDefault(d => d.Name == "Engineering")?.Id,
                        HireDate = DateTime.UtcNow.AddMonths(-18),
                        Salary = 85000,
                        PhoneNumber = "+1234567891",
                        Address = "456 Tech Avenue, City",
                        MaritalStatus = MaritalStatus.Married,
                        EmploymentType = EmploymentType.FullTime,
                        CreatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        Name = "Sarah Johnson",
                        Email = "sarah.johnson@staffedge.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Employee@123"),
                        GenderId = femaleGender?.Id,
                        UserRole = Role.Employee,
                        IsActive = true,
                        JobTitle = "HR Manager",
                        DepartmentId = departments.FirstOrDefault(d => d.Name == "Human Resources")?.Id,
                        HireDate = DateTime.UtcNow.AddMonths(-12),
                        Salary = 75000,
                        PhoneNumber = "+1234567892",
                        Address = "789 HR Boulevard, City",
                        MaritalStatus = MaritalStatus.Single,
                        EmploymentType = EmploymentType.FullTime,
                        CreatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        Name = "Michael Brown",
                        Email = "michael.brown@staffedge.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Employee@123"),
                        GenderId = maleGender?.Id,
                        UserRole = Role.Employee,
                        IsActive = true,
                        JobTitle = "Sales Representative",
                        DepartmentId = departments.FirstOrDefault(d => d.Name == "Sales")?.Id,
                        HireDate = DateTime.UtcNow.AddMonths(-8),
                        Salary = 60000,
                        PhoneNumber = "+1234567893",
                        Address = "321 Sales Street, City",
                        MaritalStatus = MaritalStatus.Single,
                        EmploymentType = EmploymentType.FullTime,
                        CreatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        Name = "Emily Davis",
                        Email = "emily.davis@staffedge.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Employee@123"),
                        GenderId = femaleGender?.Id,
                        UserRole = Role.Employee,
                        IsActive = true,
                        JobTitle = "Marketing Specialist",
                        DepartmentId = departments.FirstOrDefault(d => d.Name == "Marketing")?.Id,
                        HireDate = DateTime.UtcNow.AddMonths(-6),
                        Salary = 65000,
                        PhoneNumber = "+1234567894",
                        Address = "654 Marketing Lane, City",
                        MaritalStatus = MaritalStatus.Married,
                        EmploymentType = EmploymentType.FullTime,
                        CreatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        Name = "David Wilson",
                        Email = "david.wilson@staffedge.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Employee@123"),
                        GenderId = maleGender?.Id,
                        UserRole = Role.Employee,
                        IsActive = true,
                        JobTitle = "Software Engineer",
                        DepartmentId = departments.FirstOrDefault(d => d.Name == "Engineering")?.Id,
                        HireDate = DateTime.UtcNow.AddMonths(-4),
                        Salary = 70000,
                        PhoneNumber = "+1234567895",
                        Address = "987 Developer Road, City",
                        MaritalStatus = MaritalStatus.Single,
                        EmploymentType = EmploymentType.FullTime,
                        CreatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        Name = "Lisa Anderson",
                        Email = "lisa.anderson@staffedge.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Employee@123"),
                        GenderId = femaleGender?.Id,
                        UserRole = Role.Employee,
                        IsActive = true,
                        JobTitle = "HR Coordinator",
                        DepartmentId = departments.FirstOrDefault(d => d.Name == "Human Resources")?.Id,
                        HireDate = DateTime.UtcNow.AddMonths(-3),
                        Salary = 55000,
                        PhoneNumber = "+1234567896",
                        Address = "147 HR Circle, City",
                        MaritalStatus = MaritalStatus.Single,
                        EmploymentType = EmploymentType.FullTime,
                        CreatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        Name = "Robert Taylor",
                        Email = "robert.taylor@staffedge.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Employee@123"),
                        GenderId = maleGender?.Id,
                        UserRole = Role.Employee,
                        IsActive = true,
                        JobTitle = "Senior Sales Manager",
                        DepartmentId = departments.FirstOrDefault(d => d.Name == "Sales")?.Id,
                        HireDate = DateTime.UtcNow.AddMonths(-15),
                        Salary = 80000,
                        PhoneNumber = "+1234567897",
                        Address = "258 Sales Avenue, City",
                        MaritalStatus = MaritalStatus.Married,
                        EmploymentType = EmploymentType.FullTime,
                        CreatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        Name = "Jennifer Martinez",
                        Email = "jennifer.martinez@staffedge.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Employee@123"),
                        GenderId = femaleGender?.Id,
                        UserRole = Role.Employee,
                        IsActive = true,
                        JobTitle = "Marketing Manager",
                        DepartmentId = departments.FirstOrDefault(d => d.Name == "Marketing")?.Id,
                        HireDate = DateTime.UtcNow.AddMonths(-10),
                        Salary = 78000,
                        PhoneNumber = "+1234567898",
                        Address = "369 Marketing Drive, City",
                        MaritalStatus = MaritalStatus.Married,
                        EmploymentType = EmploymentType.FullTime,
                        CreatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        Name = "James Garcia",
                        Email = "james.garcia@staffedge.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Employee@123"),
                        GenderId = maleGender?.Id,
                        UserRole = Role.Employee,
                        IsActive = true,
                        JobTitle = "Junior Developer",
                        DepartmentId = departments.FirstOrDefault(d => d.Name == "Engineering")?.Id,
                        HireDate = DateTime.UtcNow.AddMonths(-2),
                        Salary = 55000,
                        PhoneNumber = "+1234567899",
                        Address = "741 Code Street, City",
                        MaritalStatus = MaritalStatus.Single,
                        EmploymentType = EmploymentType.FullTime,
                        CreatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        Name = "Amanda White",
                        Email = "amanda.white@staffedge.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Employee@123"),
                        GenderId = femaleGender?.Id,
                        UserRole = Role.Employee,
                        IsActive = true,
                        JobTitle = "Content Writer",
                        DepartmentId = departments.FirstOrDefault(d => d.Name == "Marketing")?.Id,
                        HireDate = DateTime.UtcNow.AddMonths(-1),
                        Salary = 50000,
                        PhoneNumber = "+1234567900",
                        Address = "852 Content Way, City",
                        MaritalStatus = MaritalStatus.Single,
                        EmploymentType = EmploymentType.PartTime,
                        CreatedAt = DateTime.UtcNow
                    }
                };

                await context.Users.AddRangeAsync(employees);
                await context.SaveChangesAsync();
            }

            // Seed Leave Balances for all employees
            var activeEmployees = await context.Users.Where(u => u.UserRole == Role.Employee && u.IsActive).ToListAsync();
            foreach (var employee in activeEmployees)
            {
                var existingBalances = await context.LeaveBalances
                    .AnyAsync(lb => lb.UserId == employee.Id);
                
                if (!existingBalances)
                {
                    var leaveBalances = new[]
                    {
                        new LeaveBalance
                        {
                            UserId = employee.Id,
                            Name = "Annual Leave",
                            Description = "Annual vacation leave",
                            TotalDays = 20,
                            UsedDays = 0,
                            AvailableDay = 20,
                            CreatedAt = DateTime.UtcNow
                        },
                        new LeaveBalance
                        {
                            UserId = employee.Id,
                            Name = "Sick Leave",
                            Description = "Medical and health-related leave",
                            TotalDays = 10,
                            UsedDays = 0,
                            AvailableDay = 10,
                            CreatedAt = DateTime.UtcNow
                        },
                        new LeaveBalance
                        {
                            UserId = employee.Id,
                            Name = "Personal Leave",
                            Description = "Personal time off",
                            TotalDays = 5,
                            UsedDays = 0,
                            AvailableDay = 5,
                            CreatedAt = DateTime.UtcNow
                        }
                    };
                    await context.LeaveBalances.AddRangeAsync(leaveBalances);
                }
            }
            await context.SaveChangesAsync();

            // Seed Work Days
            if (!await context.WorkDays.AnyAsync())
            {
                var workDays = new[]
                {
                    new WorkDay { Name = "Monday", IsActive = true },
                    new WorkDay { Name = "Tuesday", IsActive = true },
                    new WorkDay { Name = "Wednesday", IsActive = true },
                    new WorkDay { Name = "Thursday", IsActive = true },
                    new WorkDay { Name = "Friday", IsActive = true },
                    new WorkDay { Name = "Saturday", IsActive = false },
                    new WorkDay { Name = "Sunday", IsActive = false }
                };
                await context.WorkDays.AddRangeAsync(workDays);
                await context.SaveChangesAsync();
            }

            // Seed Holidays
            var currentYear = DateTime.UtcNow.Year;
            var existingHolidays = await context.Holidays
                .CountAsync(h => h.Date.Year == currentYear);
            
            if (existingHolidays == 0)
            {
                // Calculate Thanksgiving (4th Thursday of November)
                var thanksgivingDate = new DateTime(currentYear, 11, 1);
                while (thanksgivingDate.DayOfWeek != DayOfWeek.Thursday)
                {
                    thanksgivingDate = thanksgivingDate.AddDays(1);
                }
                thanksgivingDate = thanksgivingDate.AddDays(21); // 4th Thursday

                var holidays = new[]
                {
                    new Holiday
                    {
                        Name = "New Year's Day",
                        Date = new DateTime(currentYear, 1, 1),
                        Description = "New Year celebration",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new Holiday
                    {
                        Name = "Independence Day",
                        Date = new DateTime(currentYear, 7, 4),
                        Description = "National independence day",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new Holiday
                    {
                        Name = "Christmas",
                        Date = new DateTime(currentYear, 12, 25),
                        Description = "Christmas holiday",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new Holiday
                    {
                        Name = "Thanksgiving",
                        Date = thanksgivingDate,
                        Description = "Thanksgiving holiday",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    }
                };
                await context.Holidays.AddRangeAsync(holidays);
                await context.SaveChangesAsync();
            }
        }
    }
}
