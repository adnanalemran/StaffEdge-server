using System.ComponentModel.DataAnnotations;

namespace StaffEdge.BLL.DTO
{
    public class UpdateDepartmentDto
    {
        [MaxLength(50)]
        public string? Name { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public int? ManagerId { get; set; }

        public bool? IsActive { get; set; }
    }
}
