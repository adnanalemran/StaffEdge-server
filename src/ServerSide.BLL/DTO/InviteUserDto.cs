using System.ComponentModel.DataAnnotations;

namespace ServerSide.BLL.DTO
{
    public class InviteUserDto
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role ID is required")]
        [Range(1, 4, ErrorMessage = "Role ID must be between 1 and 4 (1=Admin, 2=Employee, 3=unknown, 4=UnAuthorized)")]
        public int RoleId { get; set; }

        [MaxLength(1000, ErrorMessage = "Message cannot exceed 1000 characters")]
        public string? Message { get; set; }
    }
}


