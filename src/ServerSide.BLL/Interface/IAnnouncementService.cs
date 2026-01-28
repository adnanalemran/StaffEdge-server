using ServerSide.BLL.DTO;

namespace ServerSide.BLL.Interface
{
    public interface IAnnouncementService
    {
        Task<IEnumerable<AnnouncementDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<AnnouncementDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> CreateAsync(AnnouncementDto announcementDto, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(int id, AnnouncementDto announcementDto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> ToggleStatusAsync(int id, CancellationToken cancellationToken = default);
    }
}

