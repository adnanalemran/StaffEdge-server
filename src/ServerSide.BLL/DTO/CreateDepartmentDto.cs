using System.ComponentModel.DataAnnotations;

namespace ServerSide.BLL.DTO
{
    public class CreateDepartmentDto
    {
        [Required(ErrorMessage = "Department name is required")]
        [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
        [MinLength(2, ErrorMessage = "Name must be at least 2 characters")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Manager ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Manager ID")]
        public int ManagerId { get; set; }

        public bool IsActive { get; set; } = true;
    }
}

