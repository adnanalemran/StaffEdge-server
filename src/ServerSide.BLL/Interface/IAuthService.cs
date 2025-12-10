using ServerSide.BLL.DTO;

namespace ServerSide.BLL.Interface
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> Authenticate(string email, string password);
        Task<AuthResponseDto?> Register(SignupDto signupDto);
        Task<(bool Success, string? ErrorMessage)> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto);
    }
}


