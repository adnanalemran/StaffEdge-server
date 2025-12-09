using Microsoft.EntityFrameworkCore;
using StaffEdge.DAL.Data;
using StaffEdge.DAL.Domain;
using StaffEdge.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace StaffEdge.DAL.Repository
{
    public class DepartmentRepository : Repository<Department>, IDepartmentRepository
    {
        private readonly AppDbContext _context;
        public DepartmentRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task UpdateAsync(Department department, CancellationToken cancellationToken = default)
        {
            _context.Department.Update(department);
            await Task.CompletedTask;
        }
    }
}
