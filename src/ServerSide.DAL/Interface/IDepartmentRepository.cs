using ServerSide.DAL.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerSide.DAL.Interface
{
    public interface IDepartmentRepository:IRepository<Department>
    {
        Task AddAsync(Department department, CancellationToken cancellationToken = default);
        Task RemoveAsync(Department department, CancellationToken cancellationToken = default);
    }
}

