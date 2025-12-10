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
    public class HolidayRepository: Repository<Holiday>, IHolidayRepository
    {
        private readonly AppDbContext _context;
        public HolidayRepository(AppDbContext context) :base(context)
        {
            _context = context;
        }
    }
}

