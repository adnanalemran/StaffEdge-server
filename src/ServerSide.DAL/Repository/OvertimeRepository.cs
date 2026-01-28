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
    public class OvertimeRepository : Repository<Overtime>, IOvertimeRepository
    {
        private readonly AppDbContext _context;

        public OvertimeRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Overtime>> GetByEmployeeAsync(int employeeId, DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Overtimes
                .Include(o => o.Employee)
                .Include(o => o.ApprovedBy)
                .AsNoTracking()
                .Where(o => o.EmployeeId == employeeId);

            if (startDate.HasValue)
            {
                query = query.Where(o => o.Date >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(o => o.Date <= endDate.Value);
            }

            return await query
                .OrderByDescending(o => o.Date)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Overtime>> GetPendingAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Overtimes
                .Include(o => o.Employee)
                .Include(o => o.ApprovedBy)
                .AsNoTracking()
                .Where(o => o.Status == ApprovalStatus.Pending)
                .OrderByDescending(o => o.Date)
                .ToListAsync(cancellationToken);
        }
    }
}
