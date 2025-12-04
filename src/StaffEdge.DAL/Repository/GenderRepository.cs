using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StaffEdge.DAL.Data;
using StaffEdge.DAL.Domain;
using StaffEdge.DAL.Interface;

namespace StaffEdge.DAL.Repository
{
    public class GenderRepository : Repository<Gender>, IGenderRepository
    {
        private readonly AppDbContext _context;
        public GenderRepository(AppDbContext context):base(context)
        { 
            _context = context;

        }
        //public async Task<IEnumerable<>> GetAllAsync(CancellationToken cancellationToken = default)
        //    => await _context.Genders.AsNoTracking().OrderBy(g => g.Name).ToListAsync(cancellationToken);

        //public async Task<Gender?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        //    => await _context.Genders.AsNoTracking().SingleOrDefaultAsync(g => g.Id == id, cancellationToken);

        //public async Task AddAsync(Gender gender, CancellationToken cancellationToken = default)
        //    => await _context.Genders.AddAsync(gender, cancellationToken);

        public async Task UpdateAsync(Gender gender, CancellationToken cancellationToken = default)
        {
            _context.Genders.Update(gender);
            await Task.CompletedTask;
        }

        //public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        //{
        //    var gender = await _context.Genders.FindAsync(new object?[] { id }, cancellationToken);
        //    if (gender != null)
        //    {
        //        _context.Genders.Remove(gender);
        //    }
        //}
    }
}


