using Microsoft.EntityFrameworkCore;
using ServerSide.DAL.Data;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.DAL.Repository
{
    public class PerformanceReviewRepository : Repository<PerformanceReview>, IPerformanceReviewRepository
    {
        private readonly AppDbContext _context;

        public PerformanceReviewRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<PerformanceReview>> GetByEmployeeAsync(int employeeId, CancellationToken cancellationToken = default)
        {
            return await _context.PerformanceReviews
                .Include(pr => pr.Employee)
                .Include(pr => pr.Reviewer)
                .AsNoTracking()
                .Where(pr => pr.EmployeeId == employeeId)
                .OrderByDescending(pr => pr.ReviewDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<PerformanceReview>> GetByReviewerAsync(int reviewerId, CancellationToken cancellationToken = default)
        {
            return await _context.PerformanceReviews
                .Include(pr => pr.Employee)
                .Include(pr => pr.Reviewer)
                .AsNoTracking()
                .Where(pr => pr.ReviewerId == reviewerId)
                .OrderByDescending(pr => pr.ReviewDate)
                .ToListAsync(cancellationToken);
        }
    }
}
