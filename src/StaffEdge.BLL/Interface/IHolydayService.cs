using StaffEdge.BLL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaffEdge.BLL.Interface
{
    public interface IHolydayService
    {
        Task<IEnumerable<HolidayDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<HolidayDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> CreateAsync(HolidayDto createGenderDto, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(int id, HolidayDto updateGenderDto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> ToggleStatusAsync(int id, CancellationToken cancellationToken = default);
    }
}
