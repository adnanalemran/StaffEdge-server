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
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context) => _context = context;


        public async Task<IEnumerable<User>> GetAllAsync() => await _context.Users.AsNoTracking().ToListAsync();


        public async Task<User?> GetByIdAsync(int id) => await _context.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == id);


        public async Task<User?> GetByEmailAsync(string email) =>
        await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);


        public async Task AddAsync(User user) => await _context.Users.AddAsync(user);


        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await Task.CompletedTask;
        }


        public async Task DeleteAsync(int id)
        {
            var user = await GetByIdAsync(id);
            if (user != null) _context.Users.Remove(user);
        }


        public async Task<bool> SaveChangesAsync() => await _context.SaveChangesAsync() > 0;
    }
}
