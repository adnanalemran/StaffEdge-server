using System.ComponentModel.DataAnnotations;

namespace StaffEdge.BLL.DTO
{
    public class CreateGenderDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}

