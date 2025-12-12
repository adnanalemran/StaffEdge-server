using ServerSide.BLL.DTO;
using System.Threading;

namespace ServerSide.BLL.Interface
{
    public interface IGenderService
    {
        Task<IEnumerable<GenderDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<GenderDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<GenderDto?> CreateAsync(CreateGenderDto createGenderDto, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(int id, UpdateGenderDto updateGenderDto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> ToggleStatusAsync(int id, CancellationToken cancellationToken = default);
    }
}



