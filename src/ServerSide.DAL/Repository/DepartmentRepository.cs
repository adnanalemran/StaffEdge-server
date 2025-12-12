using Microsoft.EntityFrameworkCore;
using ServerSide.DAL.Data;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ServerSide.DAL.Repository
{
    public class DepartmentRepository : Repository<Department>, IDepartmentRepository
    {
        private readonly AppDbContext _context;
        public DepartmentRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task AddAsync(Department department, CancellationToken cancellationToken = default)
            => await _context.Set<Department>().AddAsync(department, cancellationToken);

        public async Task RemoveAsync(Department department, CancellationToken cancellationToken = default)
        {
            _context.Set<Department>().Remove(department);
            await Task.CompletedTask;
        }
    }
}

