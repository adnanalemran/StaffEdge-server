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
    }
}
