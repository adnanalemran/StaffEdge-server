using StaffEdge.DAL.Domain;

namespace StaffEdge.BLL.DTO
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public UserDto User { get; set; } = null!;
    }
}


