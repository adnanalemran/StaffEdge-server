using ServerSide.DAL.Domain;

namespace ServerSide.BLL.DTO
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public UserDto User { get; set; } = null!;
    }
}



