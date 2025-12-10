using System.ComponentModel.DataAnnotations;

namespace StaffEdge.BLL.DTO
{
    public class CreateDepartmentDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        public int ManagerId { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
