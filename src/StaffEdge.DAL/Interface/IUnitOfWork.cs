using System.Threading;
using System.Threading.Tasks;

namespace StaffEdge.DAL.Interface
{
    public interface IUnitOfWork
    {
        Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}


