using ServerSide.BLL.DTO;

namespace ServerSide.BLL.Interface
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> Authenticate(string email, string password);
        Task<AuthResponseDto?> Register(SignupDto signupDto);
    }
}


