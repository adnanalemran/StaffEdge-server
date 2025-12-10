using System.ComponentModel.DataAnnotations;

namespace ServerSide.BLL.DTO
{
    public class UpdateGenderDto
    {
        [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
        [MinLength(2, ErrorMessage = "Name must be at least 2 characters")]
        public string? Name { get; set; }

        public bool? IsActive { get; set; }
    }
}


