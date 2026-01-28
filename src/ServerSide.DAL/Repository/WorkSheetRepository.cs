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
    public class WorkSheetRepository : Repository<WorkSheet>, IWorkSheetRepository
    {
        private readonly AppDbContext _context;

        public WorkSheetRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<WorkSheet>> GetByEmployeeAsync(int employeeId, DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default)
        {
            var query = _context.WorkSheets
                .Include(w => w.Employee)
                .AsNoTracking()
                .Where(w => w.EmployeeId == employeeId);

            if (startDate.HasValue)
            {
                query = query.Where(w => w.Date >= startDate.Value.Date);
            }

            if (endDate.HasValue)
            {
                query = query.Where(w => w.Date <= endDate.Value.Date);
            }

            return await query.OrderBy(w => w.Date).ToListAsync(cancellationToken);
        }

        public async Task<List<WorkSheet>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
        {
            return await _context.WorkSheets
                .Include(w => w.Employee)
                .AsNoTracking()
                .Where(w => w.Date >= startDate.Date && w.Date <= endDate.Date)
                .OrderBy(w => w.Date)
                .ThenBy(w => w.EmployeeId)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> ExistsAsync(int employeeId, DateTime date, string task, CancellationToken cancellationToken = default)
        {
            var existing = await Get(w => w.EmployeeId == employeeId && 
                                         w.Date.Date == date.Date && 
                                         w.Task == task);
            return existing != null;
        }
    }
}
