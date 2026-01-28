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
            try
            {
                return await _context.SaveChangesAsync(cancellationToken) > 0;
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
            {
                var innerMessage = ex.InnerException?.Message ?? ex.Message;
                
                // Check for common database errors and provide helpful messages
                if (innerMessage.Contains("Invalid object name") || innerMessage.Contains("does not exist"))
                {
                    throw new InvalidOperationException(
                        $"Database table not found. Please ensure migrations have been applied. Run: dotnet ef database update. Original error: {innerMessage}", 
                        ex);
                }
                
                // Preserve the inner exception for better error messages
                throw new InvalidOperationException(
                    $"Database error: {innerMessage}", 
                    ex);
            }
        }
    }
}



