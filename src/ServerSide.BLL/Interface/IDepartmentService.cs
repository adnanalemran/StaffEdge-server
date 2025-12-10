using ServerSide.BLL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerSide.BLL.Interface
{
    public interface IDepartmentService
    {
        Task<IEnumerable<DepartmentDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<DepartmentDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<DepartmentDto?> CreateAsync(CreateDepartmentDto createDepartmentDto, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(int id, UpdateDepartmentDto updateDepartmentDto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> ToggleStatusAsync(int id, CancellationToken cancellationToken = default);
    }
}

