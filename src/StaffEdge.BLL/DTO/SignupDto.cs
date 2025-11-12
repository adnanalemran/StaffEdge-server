using System.ComponentModel.DataAnnotations;

namespace StaffEdge.BLL.DTO
{
    public class SignupDto
    {
        [Required(ErrorMessage = "Please Enter Name.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please Enter Email.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please Enter Password.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        public string Password { get; set; } = string.Empty;

        public int? GenderId { get; set; }
        public string? PhoneNumber { get; set; }
    }
}

