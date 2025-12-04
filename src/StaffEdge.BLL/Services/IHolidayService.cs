using StaffEdge.BLL.DTO;

namespace StaffEdge.BLL.Services
{
    public interface IHolidayService
    {
        Task<IEnumerable<HolidayDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<HolidayDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> CreateAsync(HolidayDto createGenderDto, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(int id, HolidayDto updateGenderDto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> ToggleStatusAsync(int id, CancellationToken cancellationToken = default);
    }
}