using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ServerSide.DAL.Data;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;

namespace ServerSide.DAL.Repository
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



