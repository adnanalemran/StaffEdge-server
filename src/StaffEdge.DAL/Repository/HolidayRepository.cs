using Microsoft.EntityFrameworkCore;
using StaffEdge.DAL.Data;
using StaffEdge.DAL.Domain;
using StaffEdge.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaffEdge.DAL.Repository
{
    public class HolidayRepository: Repository<Holiday>, IHolidayRepository
    {
        private readonly AppDbContext _context;
        public HolidayRepository(AppDbContext context) :base(context)
              {
            _context = context;

        }

        //public async Task<IEnumerable<Holiday>> GetAllAsync(CancellationToken cancellationToken = default)
        // => await _context.Holidays.AsNoTracking().OrderBy(g => g.Name).ToListAsync(cancellationToken);

        //public async Task<Holiday?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        //    => await _context.Holidays.AsNoTracking().SingleOrDefaultAsync(g => g.Id == id, cancellationToken);

        //public async Task AddAsync(Holiday holiday, CancellationToken cancellationToken = default)
        //    => await _context.Holidays.AddAsync(holiday, cancellationToken);

        public async Task UpdateAsync(Holiday holiday, CancellationToken cancellationToken = default)
        {
            _context.Holidays.Update(holiday);
            await Task.CompletedTask;
        }

        //public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        //{
        //    var holyday = await _context.Holidays.FindAsync(new object?[] { id }, cancellationToken);
        //    if (holyday != null)
        //    {
        //        _context.Holidays.Remove(holyday);
        //    }
        //}

    }
}
