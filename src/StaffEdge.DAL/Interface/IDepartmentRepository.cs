using StaffEdge.DAL.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaffEdge.DAL.Interface
{
    public interface IDepartmentRepository:IRepository<Department>
    {
        Task UpdateAsync(Department department, CancellationToken cancellationToken = default);
    }
}
