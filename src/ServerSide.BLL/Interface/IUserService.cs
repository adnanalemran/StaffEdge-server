using ServerSide.BLL.DTO;
using System.Threading;

namespace ServerSide.BLL.Interface
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetUsersAsync(CancellationToken cancellationToken = default);
        Task<PagedResult<UserDto>> GetUsersPagedAsync(int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
        Task<UserDto?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<UserDto?> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<bool> CreateUserAsync(CreateUserDto createUserDto, CancellationToken cancellationToken = default);
        Task<bool> UpdateUserAsync(int id, UpdateUserDto updateUserDto, CancellationToken cancellationToken = default);
        Task<bool> DeleteUserAsync(int id, CancellationToken cancellationToken = default);
        Task<(bool Success, string? GeneratedPassword, string? ErrorMessage)> InviteUserAsync(InviteUserDto inviteUserDto, CancellationToken cancellationToken = default);
    }
}


