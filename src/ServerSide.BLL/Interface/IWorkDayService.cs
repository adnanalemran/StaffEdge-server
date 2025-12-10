using ServerSide.BLL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerSide.BLL.Interface
{
    public interface IWorkDayService
    {
        Task<IEnumerable<WorkdayDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<WorkdayDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> CreateAsync(CreateGenderDto createGenderDto, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(int id, UpdateGenderDto updateGenderDto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> ToggleStatusAsync(int id, CancellationToken cancellationToken = default);
    }
}

