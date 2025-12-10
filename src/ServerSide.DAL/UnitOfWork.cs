using System.Threading;
using System.Threading.Tasks;
using ServerSide.DAL.Data;
using ServerSide.DAL.Interface;

namespace ServerSide.DAL
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context) => _context = context;

        public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}



