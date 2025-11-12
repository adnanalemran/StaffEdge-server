using StaffEdge.BLL.DTO;

namespace StaffEdge.BLL.Interface
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> Authenticate(string email, string password);
        Task<AuthResponseDto?> Register(SignupDto signupDto);
    }
}

