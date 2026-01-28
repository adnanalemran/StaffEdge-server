using Microsoft.EntityFrameworkCore;
using ServerSide.DAL.Data;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.DAL.Repository
{
    public class AttendanceRepository : Repository<Attendance>, IAttendanceRepository
    {
        private readonly AppDbContext _context;

        public AttendanceRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Attendance>> GetByEmployeeAsync(int employeeId, DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Attendances
                .Include(a => a.Employee)
                .AsNoTracking()
                .Where(a => a.EmployeeId == employeeId);

            if (startDate.HasValue)
            {
                query = query.Where(a => a.ClockInTime >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(a => a.ClockInTime <= endDate.Value);
            }

            return await query
                .OrderByDescending(a => a.ClockInTime)
                .ToListAsync(cancellationToken);
        }

        public async Task<Attendance?> GetTodayAttendanceAsync(int employeeId, CancellationToken cancellationToken = default)
        {
            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);

            return await _context.Attendances
                .Include(a => a.Employee)
                .AsNoTracking()
                .Where(a => a.EmployeeId == employeeId && 
                           a.ClockInTime >= today && 
                           a.ClockInTime < tomorrow)
                .OrderByDescending(a => a.ClockInTime)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<List<Attendance>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
        {
            return await _context.Attendances
                .Include(a => a.Employee)
                .AsNoTracking()
                .Where(a => a.ClockInTime >= startDate && a.ClockInTime <= endDate)
                .OrderByDescending(a => a.ClockInTime)
                .ToListAsync(cancellationToken);
        }
    }
}
