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
    }
}


