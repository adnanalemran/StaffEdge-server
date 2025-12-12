using Microsoft.EntityFrameworkCore;
using ServerSide.DAL.Data;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerSide.DAL.Repository
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        private IQueryable<User> UsersWithGender(bool asNoTracking = true)
        {
            var query = _context.Users
                .Include(u => u.Gender)
                .Include(u => u.Department);
            return asNoTracking ? query.AsNoTracking() : query;
        }

        public async Task<IEnumerable<User>> GetAllAsync(CancellationToken cancellationToken = default) =>
            await UsersWithGender().ToListAsync(cancellationToken);


        public async Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            await UsersWithGender(asNoTracking: false).SingleOrDefaultAsync(u => u.Id == id, cancellationToken);


        public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
            await UsersWithGender(asNoTracking: false).FirstOrDefaultAsync(u => u.Email == email, cancellationToken);


        public async Task AddAsync(User user, CancellationToken cancellationToken = default) 
            => await _context.Users.AddAsync(user, cancellationToken);


        public async Task UpdateAsync(User user, CancellationToken cancellationToken = default)
        {
            _context.Users.Update(user);
            await Task.CompletedTask;
        }


        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var user = await _context.Users.FindAsync(new object[] { id }, cancellationToken);
            if (user != null) _context.Users.Remove(user);
        }


        public async Task<(IEnumerable<User> Items, int Total)> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            var query = UsersWithGender();
            var total = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
            return (items, total);
        }

        public async Task<bool> SaveChangesAsync() => await _context.SaveChangesAsync() > 0;
    }
}

